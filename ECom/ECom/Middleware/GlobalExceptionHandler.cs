using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.Reflection;
using System.Security;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ECom.Middleware
{
    /// <summary>
    /// The one JSON shape every error response uses, so the website can show all errors the same way.
    /// </summary>
    public sealed class ApiErrorResponse
    {
        public int status { get; set; }
        public string title { get; set; } = string.Empty;
        public string detail { get; set; } = string.Empty;
        public string hint { get; set; } = string.Empty;

        // Only present when there are field errors (model validation, Identity errors).
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IDictionary<string, string[]>? errors { get; set; }

        public string traceId { get; set; } = string.Empty;
    }

    /// <summary>
    /// Builds and writes <see cref="ApiErrorResponse"/> bodies. Used by the exception handler,
    /// Program.cs (auth, rate limit, CSRF, status code pages, model validation) and the controllers.
    /// </summary>
    public static class ApiErrors
    {
        public const string ContentType = "application/problem+json";
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        public const string HintCheckInput = "Check what you entered and try again.";
        public const string HintNotFound = "It may have been removed. Reload the page and try again.";
        public const string HintSignIn = "Sign in and try again.";
        public const string HintSignInAgain = "Sign in again.";
        public const string HintServer = "Try again. If it keeps happening, contact support with the trace ID.";
        public const string HintReload = "This can't be done in its current state. Reload and check.";

        public static string TraceId(HttpContext context) => Activity.Current?.Id ?? context.TraceIdentifier;

        /// <summary>Creates an error body. Anything left null gets the default text for the status.</summary>
        public static ApiErrorResponse Create(HttpContext context, int status, string? detail = null, string? hint = null,
            string? title = null, IDictionary<string, string[]>? errors = null)
        {
            (string defaultTitle, string defaultDetail, string defaultHint) = Defaults(status, context.Request.Method);
            return new ApiErrorResponse
            {
                status = status,
                title = title ?? defaultTitle,
                detail = string.IsNullOrWhiteSpace(detail) ? defaultDetail : detail,
                hint = hint ?? defaultHint,
                errors = errors is { Count: > 0 } ? errors : null,
                traceId = TraceId(context),
            };
        }

        public static Task WriteAsync(HttpContext context, ApiErrorResponse body, CancellationToken cancellationToken = default)
        {
            context.Response.StatusCode = body.status;
            return context.Response.WriteAsJsonAsync(body, JsonOptions, ContentType, cancellationToken);
        }

        /// <summary>For controllers: an error in our shape as an action result.</summary>
        public static IActionResult Result(HttpContext context, int status, string? detail = null, string? hint = null, string? title = null,
            IDictionary<string, string[]>? errors = null)
        {
            ObjectResult result = new ObjectResult(Create(context, status, detail, hint, title, errors)) { StatusCode = status };
            result.ContentTypes.Add(ContentType);
            return result;
        }

        /// <summary>Identity errors (sign-up, password change/reset, roles) in our shape: 400 with errors keyed by the Identity code.</summary>
        public static IActionResult FromIdentity(HttpContext context, IdentityResult identityResult)
        {
            Dictionary<string, string[]> errors = identityResult.Errors
                .GroupBy(error => string.IsNullOrWhiteSpace(error.Code) ? "identity" : error.Code)
                .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray());
            string detail = string.Join(" ", identityResult.Errors.Select(error => error.Description));
            return Result(context, StatusCodes.Status400BadRequest, detail, "Fix the problems listed and try again.", "Request rejected", errors);
        }

        /// <summary>[ApiController] model validation (InvalidModelStateResponseFactory).</summary>
        public static IActionResult FromModelState(ActionContext context)
        {
            Dictionary<string, string[]> errors = context.ModelState
                .Where(entry => entry.Value != null && entry.Value.Errors.Count > 0)
                .ToDictionary(
                    entry => FieldName(entry.Key),
                    entry => entry.Value!.Errors.Select(error => FieldMessage(entry.Key, error)).Distinct().ToArray());

            // When the body has field errors, the extra "The request field is required." entry for the
            // action's body parameter only repeats them, so drop it.
            HashSet<string> parameterNames = context.ActionDescriptor.Parameters.Select(parameter => parameter.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (errors.Keys.Any(key => !parameterNames.Contains(key)))
            {
                foreach (string name in errors.Keys.Where(parameterNames.Contains).ToList())
                {
                    errors.Remove(name);
                }
            }
            return Result(context.HttpContext, StatusCodes.Status400BadRequest, "Some fields are missing or not valid.",
                "Check the highlighted fields.", "Validation failed", errors);
        }

        /// <summary>
        /// UseStatusCodePages: fills in any 4xx/5xx response that has no body yet
        /// (unknown route 404, 405, and bare NotFound() / Unauthorized() / BadRequest() from controllers).
        /// </summary>
        public static Task WriteStatusCodePageAsync(StatusCodeContext context)
        {
            HttpContext httpContext = context.HttpContext;
            return WriteAsync(httpContext, Create(httpContext, httpContext.Response.StatusCode), httpContext.RequestAborted);
        }

        /// <summary>Last resort for UseExceptionHandler if no IExceptionHandler handled the exception.</summary>
        public static Task WriteFallbackAsync(HttpContext context) =>
            WriteAsync(context, Create(context, StatusCodes.Status500InternalServerError), context.RequestAborted);

        // JSON reader messages name .NET types and byte positions; replace them with plain words.
        private static string FieldMessage(string key, Microsoft.AspNetCore.Mvc.ModelBinding.ModelError error)
        {
            bool fromJsonReader = error.Exception != null || error.ErrorMessage.Contains("Path: $", StringComparison.Ordinal);
            if (fromJsonReader)
            {
                return key == "$" || string.IsNullOrEmpty(key) ? "The request body isn't valid JSON." : "This value has the wrong type or format.";
            }
            return string.IsNullOrWhiteSpace(error.ErrorMessage) ? "This value is not valid." : error.ErrorMessage;
        }

        // "$.email" -> "email", "$" (whole body) -> "body".
        private static string FieldName(string key)
        {
            if (key == "$" || string.IsNullOrEmpty(key))
            {
                return "body";
            }
            return key.StartsWith("$.", StringComparison.Ordinal) ? key[2..] : key;
        }

        private static (string title, string detail, string hint) Defaults(int status, string method) => status switch
        {
            400 => ("Bad request", "The request could not be processed.", HintCheckInput),
            401 => ("Not signed in", "You need to be signed in to do this.", HintSignIn),
            403 => ("Not allowed", "You don't have permission to do this.", "If you think you should, ask an administrator."),
            404 => ("Not found", "We couldn't find what you asked for.", HintNotFound),
            405 => ("Method not allowed", $"This address doesn't accept {method} requests.", "Check the HTTP method (GET, POST, PUT, PATCH, DELETE) for this endpoint."),
            409 => ("Conflict", "This conflicts with the current data.", "Reload and try again."),
            413 => ("Request too large", "The request is too large.", "Send a smaller file or less data."),
            415 => ("Unsupported content type", "The request body has a content type this endpoint doesn't accept.", "Send JSON with Content-Type: application/json."),
            429 => ("Too many requests", "You've made too many requests in a short time.", "Too many attempts; wait a minute and try again."),
            500 => ("Server error", "Something went wrong on our side.", HintServer),
            501 => ("Not available", "This feature isn't available yet.", "Try again later or contact support."),
            502 => ("Outside service error", "An outside service didn't answer.", "Try again in a minute."),
            503 => ("Service unavailable", "The service isn't available right now.", "Try again later."),
            _ => (ReasonPhrases.GetReasonPhrase(status) is { Length: > 0 } phrase ? phrase : "Error",
                  "The request could not be completed.", status >= 500 ? HintServer : HintCheckInput),
        };
    }

    /// <summary>
    /// Global exception handler: turns every exception into an <see cref="ApiErrorResponse"/> with the right
    /// status code and a hint, and logs it with the trace ID. Exception internals never reach the client.
    /// </summary>
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        // Service messages are written for users, so they are passed on as "detail" only when the
        // exception was thrown by our Services assembly. The same exception types thrown by EF or the
        // framework would carry internals, so those become a generic 500.
        private static readonly Assembly ServicesAssembly = typeof(Services.AuthService).Assembly;
        private static readonly Regex ErrorPrefix = new Regex(@"^\s*Error!\s*", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private const string HintStock = "Lower the quantity or remove the item.";
        private const string HintDuplicate = "It already exists. Use the existing one or change the name or code.";
        private const string HintCart = "Your cart may have expired. Add the items again.";

        // InvalidOperationException messages from the services, checked in order (case-insensitive).
        private static readonly (Regex pattern, int status, string? title, string hint)[] InvalidOperationRules =
        {
            (Rule(@"^paystack\b.*\bfailed"), StatusCodes.Status502BadGateway, "Payment service error", "The payment service didn't answer. Try again in a minute."),
            (Rule(@"not configured"), StatusCodes.Status500InternalServerError, null, ApiErrors.HintServer),
            (Rule(@"configure the store settings"), StatusCodes.Status503ServiceUnavailable, "Shop not ready", "The shop isn't set up yet. Try again later."),
            (Rule(@"failed to sign-in"), StatusCodes.Status401Unauthorized, "Sign-in failed", "Check your email and password. After several failed tries the account is locked for a few minutes."),
            (Rule(@"refresh token has expired|failed to validate token"), StatusCodes.Status401Unauthorized, "Session expired", ApiErrors.HintSignInAgain),
            (Rule(@"no active roles"), StatusCodes.Status403Forbidden, "No access", "Contact support to get access."),
            (Rule(@"failed to create account"), StatusCodes.Status400BadRequest, "Account not created", "The email may already be registered, or the password doesn't meet the rules (8+ characters, upper and lower case, a digit, a symbol)."),
            (Rule(@"cart could not be found|not found in your cart"), StatusCodes.Status404NotFound, "Not found", HintCart),
            (Rule(@"not found|cannot be found|could not be found|does not exist"), StatusCodes.Status404NotFound, "Not found", ApiErrors.HintNotFound),
            (Rule(@"in stock|exceeds the current stock|no longer available|out of stock"), StatusCodes.Status409Conflict, "Not enough stock", HintStock),
            (Rule(@"already|duplicate|same properties"), StatusCodes.Status409Conflict, "Already exists", HintDuplicate),
            (Rule(@"cannot be cancelled|cannot be updated|unable to process|middle of a sale|is deleted|existing shipment|references active products|used by an active shipment|expired coupon|failed to initiate payment"),
                StatusCodes.Status409Conflict, "Not possible right now", ApiErrors.HintReload),
            (Rule(@"coupon is invalid|add items worth"), StatusCodes.Status400BadRequest, "Coupon not accepted", "Check the coupon code and the cart total."),
            (Rule(@"cart is empty|could not process your order"), StatusCodes.Status400BadRequest, "Cart is empty", "Add items to your cart first."),
        };

        private readonly ILogger<GlobalExceptionHandler> _logger;
        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            string traceId = ApiErrors.TraceId(httpContext);

            // The client went away: nobody is left to read a body.
            if (httpContext.RequestAborted.IsCancellationRequested && exception is OperationCanceledException or IOException)
            {
                _logger.LogDebug("Request aborted by the client: {Method} {Path} (traceId {TraceId})",
                    httpContext.Request.Method, httpContext.Request.Path, traceId);
                return true;
            }

            (int status, string? title, string? detail, string? hint) = Map(exception);

            if (status >= 500)
            {
                _logger.LogError(exception, "{Status} for {Method} {Path} (traceId {TraceId})",
                    status, httpContext.Request.Method, httpContext.Request.Path, traceId);
            }
            else
            {
                _logger.LogWarning("{Status} for {Method} {Path} (traceId {TraceId}): {ExceptionType}: {Message}",
                    status, httpContext.Request.Method, httpContext.Request.Path, traceId, exception.GetType().Name, exception.Message);
            }

            await ApiErrors.WriteAsync(httpContext, ApiErrors.Create(httpContext, status, detail, hint, title), cancellationToken);
            return true;
        }

        private static (int status, string? title, string? detail, string? hint) Map(Exception exception)
        {
            switch (exception)
            {
                case BadHttpRequestException badRequest:
                    return (badRequest.StatusCode, null, "The request could not be read.", ApiErrors.HintCheckInput);

                case JsonException:
                    return (StatusCodes.Status400BadRequest, "Invalid JSON", "The request body isn't valid JSON.", ApiErrors.HintCheckInput);

                case SecurityTokenExpiredException:
                    return (StatusCodes.Status401Unauthorized, "Session expired", "Your session has expired.", ApiErrors.HintSignInAgain);

                case SecurityTokenException:
                case SecurityException:
                    return (StatusCodes.Status401Unauthorized, "Not signed in", "Your sign-in could not be verified.", ApiErrors.HintSignInAgain);

                case UnauthorizedAccessException:
                    return (StatusCodes.Status403Forbidden, null, null, "Your account can't do this. Ask an administrator if you need access.");

                case KeyNotFoundException:
                    return (StatusCodes.Status404NotFound, null, null, ApiErrors.HintNotFound);

                // Must come before DbUpdateException (it derives from it).
                case DbUpdateConcurrencyException:
                    return (StatusCodes.Status409Conflict, "Changed by someone else", "Someone else changed this while you were working on it.",
                        "Reload and try again.");

                case DbUpdateException dbUpdate:
                    return MapDatabaseError(dbUpdate);

                case NotImplementedException:
                    return (StatusCodes.Status501NotImplemented, null, null, null);

                case ArgumentNullException:
                    return ServerError();

                case ArgumentException when FromServices(exception):
                    return (StatusCodes.Status400BadRequest, "Bad request", Clean(exception.Message), ArgumentHint(exception.Message));

                case InvalidOperationException when FromServices(exception):
                    return MapServiceInvalidOperation(exception.Message);

                case HttpRequestException:
                case TaskCanceledException: // HttpClient timeout (a client abort was handled earlier)
                case brevo_csharp.Client.ApiException:
                    return OutsideServiceError(exception);

                default:
                    // e.g. CloudinaryService throws a plain Exception when Cloudinary sends a bad response.
                    if (exception.GetType() == typeof(Exception) && FromServices(exception))
                    {
                        return OutsideServiceError(exception);
                    }
                    return ServerError();
            }
        }

        private static (int, string?, string?, string?) MapServiceInvalidOperation(string rawMessage)
        {
            string message = Clean(rawMessage);
            foreach ((Regex pattern, int status, string? title, string hint) in InvalidOperationRules)
            {
                if (!pattern.IsMatch(message))
                {
                    continue;
                }
                return status switch
                {
                    // Server setup problem: the text describes our configuration, so it stays in the log.
                    StatusCodes.Status500InternalServerError => ServerError(),
                    // Paystack's status code is in the message; the user only needs to know it failed.
                    StatusCodes.Status502BadGateway => (status, title, "The payment service didn't answer.", hint),
                    _ => (status, title, message, hint),
                };
            }
            return (StatusCodes.Status400BadRequest, "Bad request", message, ApiErrors.HintCheckInput);
        }

        private static (int, string?, string?, string?) MapDatabaseError(DbUpdateException exception)
        {
            // Never the SQL text: only the error number decides the message.
            int? number = (exception.InnerException as SqlException)?.Number;
            return number switch
            {
                2601 or 2627 => (StatusCodes.Status409Conflict, "Already exists", "A record with the same value already exists.", HintDuplicate),
                547 => (StatusCodes.Status409Conflict, "Still in use", "It's still linked to other records.", "Remove or change the linked items first."),
                _ => (StatusCodes.Status400BadRequest, "Not saved", "We couldn't save your changes.", "Check the values (for example, text that is too long or a missing field) and try again."),
            };
        }

        private static (int, string?, string?, string?) OutsideServiceError(Exception exception)
        {
            string trace = exception.StackTrace ?? string.Empty;
            string service =
                exception is brevo_csharp.Client.ApiException || trace.Contains("EmailService") ? "email" :
                trace.Contains("PaystackService") || trace.Contains("PaymentService") ? "payment" :
                trace.Contains("CloudinaryService") || trace.Contains("ImageService") ? "image" :
                "outside";
            string name = service == "outside" ? "An outside service" : $"The {service} service";
            return (StatusCodes.Status502BadGateway, "Outside service error", $"{name} didn't answer.", "Try again in a minute.");
        }

        private static (int, string?, string?, string?) ServerError() =>
            (StatusCodes.Status500InternalServerError, null, null, null);

        private static string ArgumentHint(string message)
        {
            if (Regex.IsMatch(message, "user or a guest ID", RegexOptions.IgnoreCase))
                return "Sign in, or add an item to your cart first.";
            if (Regex.IsMatch(message, "deliver|ship outside", RegexOptions.IgnoreCase))
                return "Choose an address in Kenya, Tanzania, Uganda or Ethiopia, or pick Pickup.";
            if (Regex.IsMatch(message, "image", RegexOptions.IgnoreCase))
                return "Use a JPEG, PNG or WebP image under 5 MB.";
            if (Regex.IsMatch(message, "already exists|exists already", RegexOptions.IgnoreCase))
                return HintDuplicate;
            return ApiErrors.HintCheckInput;
        }

        private static bool FromServices(Exception exception) =>
            exception.TargetSite?.DeclaringType?.Assembly == ServicesAssembly;

        private static string Clean(string message) => ErrorPrefix.Replace(message, string.Empty).Trim();

        private static Regex Rule(string pattern) => new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    }
}
