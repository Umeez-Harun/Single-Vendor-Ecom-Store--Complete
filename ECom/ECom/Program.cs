using brevo_csharp.Api;
using Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServiceContracts;
using Services;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using System.Security;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddRouting();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireDigit = true;
    options.Password.RequiredUniqueChars = 3;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
}).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICouponService, CouponService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IVariantService, VariantService>();
builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IPaystackService, PaystackService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<IShipmentService, ShipmentService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICookieService, CookieService>();

// CORS: the website runs on another origin and sends cookies, so the origins must be listed
// (never AllowAnyOrigin together with credentials). Configure with "Cors:Origins" (array).
const string WebsiteCorsPolicy = "Website";
string[] corsOrigins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() is { Length: > 0 } configuredOrigins
    ? configuredOrigins
    : new[] { "http://localhost:8080" };
builder.Services.AddCors(options =>
{
    options.AddPolicy(WebsiteCorsPolicy, policy =>
    {
        policy.WithOrigins(corsOrigins)
              .AllowCredentials()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Cross-site cookies: CookieService writes accessToken / refreshToken / guestID with SameSite=Lax,
// which the browser will not send from the website's origin. Force SameSite=None + Secure on
// every cookie appended or deleted (a delete must carry the same attributes to work cross-site).
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.None;
    options.Secure = CookieSecurePolicy.Always;
    options.OnAppendCookie = context =>
    {
        context.CookieOptions.SameSite = SameSiteMode.None;
        context.CookieOptions.Secure = true;
    };
    options.OnDeleteCookie = context =>
    {
        context.CookieOptions.SameSite = SameSiteMode.None;
        context.CookieOptions.Secure = true;
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var config = new brevo_csharp.Client.Configuration();
config.ApiKey.Add("api-key", builder.Configuration["Brevo:Key"]);

builder.Services.AddSingleton(config);
builder.Services.AddScoped<TransactionalEmailsApi>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,

        ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            context.Token = context.Request.Cookies["accessToken"];
            return Task.CompletedTask;
        }
    };
});

// Every limit is per client IP. Before, each limiter was one shared bucket for the whole server
// (e.g. "Auth" allowed 5 sign-ins per minute for all users together).
// Note: behind a reverse proxy, configure forwarded headers so RemoteIpAddress is the real client.
static string ClientKey(HttpContext context) => context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

static void AddPerClientPolicy(RateLimiterOptions options, string name, int permitLimit)
{
    options.AddPolicy(name, context => RateLimitPartition.GetFixedWindowLimiter(ClientKey(context), _ => new FixedWindowRateLimiterOptions
    {
        PermitLimit = permitLimit,
        Window = TimeSpan.FromMinutes(1),
        QueueLimit = 0
    }));
}

builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        return RateLimitPartition.GetFixedWindowLimiter(ClientKey(context), _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 100,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });
    });
    AddPerClientPolicy(options, "General", 100);
    AddPerClientPolicy(options, "Auth", 5);
    AddPerClientPolicy(options, "Order", 5);
    AddPerClientPolicy(options, "Cart", 30);
    AddPerClientPolicy(options, "WebHook", 60);
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    // Swagger "Try it out" must pass the CSRF guard below too.
    options.UseRequestInterceptor("(req) => { req.headers['X-Requested-With'] = 'fetch'; return req; }");
});

// Before anything that writes cookies.
app.UseCookiePolicy();

app.UseRouting();

app.UseCors(WebsiteCorsPolicy);

// Error mapping (after CORS so error responses keep the CORS headers and the website can read them).
// Services signal bad input / invalid state with ArgumentException / InvalidOperationException.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex) when (!context.Response.HasStarted)
    {
        (int status, string title, string? detail) = ex switch
        {
            SecurityTokenException or SecurityException => (StatusCodes.Status401Unauthorized, "Unauthorized", null),
            // ArgumentNullException is a bug or missing configuration, not bad input: leave it a 500.
            ArgumentException and not ArgumentNullException or InvalidOperationException => (StatusCodes.Status400BadRequest, "Bad Request", ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", null)
        };
        if (status == StatusCodes.Status500InternalServerError)
        {
            context.RequestServices.GetRequiredService<ILogger<Program>>().LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
        }
        context.Response.StatusCode = status;
        await Results.Problem(statusCode: status, title: title, detail: detail).ExecuteAsync(context);
    }
});

// CSRF guard. With SameSite=None the browser also sends the auth cookies on requests started by
// other websites. A custom header forces a CORS preflight, which other origins fail, so any
// state-changing /api request must carry "X-Requested-With: fetch".
// Paystack webhooks are called server to server and are exempt (they verify a signature instead).
string[] csrfExemptPaths = { "/api/payments/payment/verify", "/api/payments/refund/verify" };
app.Use(async (context, next) =>
{
    HttpRequest request = context.Request;
    bool isSafeMethod = HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method) || HttpMethods.IsOptions(request.Method);
    if (!isSafeMethod
        && request.Path.StartsWithSegments("/api")
        && !(HttpMethods.IsPost(request.Method) && csrfExemptPaths.Any(path => request.Path.Equals(path, StringComparison.OrdinalIgnoreCase)))
        && !string.Equals(request.Headers["X-Requested-With"], "fetch", StringComparison.Ordinal))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        await Results.Problem(statusCode: StatusCodes.Status403Forbidden, title: "Forbidden",
            detail: "Missing header X-Requested-With: fetch").ExecuteAsync(context);
        return;
    }
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimiter();

app.MapControllers();


app.Run();

/*IMPORTANT INCOMPLETE ACTIONS 
 1. Concurrency control */