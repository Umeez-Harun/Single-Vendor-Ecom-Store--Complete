using ECom.Middleware;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using ServiceContracts;
using ServiceContracts.DTOs.AuthDTO;
using ServiceContracts.Enums;
using System.Security;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    /// <summary>The signed-in user, as returned by GET /api/Auth/me.</summary>
    public record MeResponse(Guid id, string? email, string name, string[] roles);

    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("Auth")]
    public class AuthController : ControllerBase
    {
        private const string AccessTokenCookie = "accessToken";
        private const string RefreshTokenCookie = "refreshToken";

        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;
        private readonly ICookieService _cookieService;
        private readonly UserManager<ApplicationUser> _userManager;
        public AuthController(IAuthService authService, IJwtService jwtService, ICookieService cookieService, UserManager<ApplicationUser> userManager)
        {
            _authService = authService;
            _jwtService = jwtService;
            _cookieService = cookieService;
            _userManager = userManager;
        }

        // Public sign-up only creates customers. Admins must not be self-assigned.
        [AllowAnonymous]
        [HttpPost("sign-up")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SignUp(UserAddRequest request)
        {
            if (!string.Equals(request.role, Roles.Customer.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return ApiErrors.Result(HttpContext, StatusCodes.Status400BadRequest,
                    $"Sign-up can only create a '{Roles.Customer}' account.", $"Send \"role\": \"{Roles.Customer}\".", "Role not allowed");
            }
            request.role = Roles.Customer.ToString();

            IdentityResult response = await _authService.SignUp(request);
            if (response.Succeeded)
            {
                return NoContent();
            }
            return ApiErrors.FromIdentity(HttpContext, response);
        }

        // An admin creates another admin. Same rules as sign-up, but the role is always Admin.
        // SignUp only creates the account: it does not sign anyone in or write cookies, so the
        // creating admin's session is not touched.
        [Authorize(Roles = "Admin")]
        [HttpPost("admin-create")]
        [ProducesResponseType(typeof(MeResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateAdmin(UserAddRequest request)
        {
            request.role = Roles.Admin.ToString();

            IdentityResult result = await _authService.SignUp(request);
            if (!result.Succeeded)
            {
                return ApiErrors.FromIdentity(HttpContext, result);
            }
            ApplicationUser? user = await _userManager.FindByEmailAsync(request.email);
            if (user == null)
            {
                return ApiErrors.Result(HttpContext, StatusCodes.Status500InternalServerError);
            }
            string name = $"{user.firstName} {user.lastName}".Trim();
            return Ok(new MeResponse(user.Id, user.Email, name, new[] { Roles.Admin.ToString() }));
        }

        // Sets the accessToken / refreshToken cookies. The token fields in the body are empty.
        [AllowAnonymous]
        [HttpPost("sign-in")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SignIn(SignInRequest request)
        {
            AuthResponse response = await _authService.SignIn(request);
            return Ok(response);
        }

        // POST (it changes state). Anonymous so an expired session can still clear its cookies.
        [AllowAnonymous]
        [HttpPost("sign-out")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout()
        {
            await _authService.SignOut();

            // CookieService.DeleteAuthCookie deletes "AccessToken" / "RefreshToken" (wrong case),
            // so delete the real cookie names here. The cookie policy adds SameSite=None; Secure.
            CookieOptions options = new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
            };
            Response.Cookies.Delete(AccessTokenCookie, options);
            Response.Cookies.Delete(RefreshTokenCookie, options);
            return Ok();
        }

        // Who is signed in. The website calls this after a reload.
        [Authorize]
        [HttpGet("me")]
        [EnableRateLimiting("General")]
        [ProducesResponseType(typeof(MeResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Me()
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            // The JWT only carries the id and the role, so email and name come from the user store.
            ApplicationUser? user = await _userManager.FindByIdAsync(userID);
            if (user == null || !user.isActive)
            {
                return Unauthorized();
            }
            string[] roles = User.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToArray();
            if (roles.Length == 0)
            {
                roles = (await _userManager.GetRolesAsync(user)).ToArray();
            }
            string name = $"{user.firstName} {user.lastName}".Trim();
            return Ok(new MeResponse(user.Id, user.Email, name, roles));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("role/create/{role}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> CreateRole(string role)
        {
            IdentityResult result = await _authService.CreateRole(role);
            if (result.Succeeded)
            {
                return Ok();
            }
            return ApiErrors.FromIdentity(HttpContext, result);
        }

        // Body is a JSON string, e.g. "user@example.com".
        [AllowAnonymous]
        [HttpPost("password-forgot")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RequestPasswordReset([FromBody] string email)
        {
            await _authService.ForgotPassword(email);
            return Ok();
        }

        [AllowAnonymous]
        [HttpPost("password-reset")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword(PasswordResetRequest request)
        {
            IdentityResult result = await _authService.ResetPassword(request);
            if (result.Succeeded)
            {
                return Ok();
            }
            return ApiErrors.FromIdentity(HttpContext, result);
        }

        [Authorize]
        [HttpPost("password-change")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ChangePassword(PasswordChangeRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            IdentityResult result = await _authService.ChangePassword(userID, request.oldPassword, request.newPassword);
            if (result.Succeeded)
            {
                return Ok();
            }
            return ApiErrors.FromIdentity(HttpContext, result);
        }

        // Refresh. The browser cannot read the HttpOnly cookies, so the body may be empty ({}):
        // the tokens are then taken from the accessToken / refreshToken cookies. New tokens are
        // written back as cookies; the token fields in the response body are empty.
        [AllowAnonymous]
        [HttpPost("token-generate")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GenerateToken([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] TokenRequest? request)
        {
            string? token = string.IsNullOrWhiteSpace(request?.token) ? Request.Cookies[AccessTokenCookie] : request.token;
            string? refreshToken = string.IsNullOrWhiteSpace(request?.refreshToken) ? Request.Cookies[RefreshTokenCookie] : request.refreshToken;
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(refreshToken))
            {
                return Unauthorized();
            }

            ClaimsPrincipal principal;
            try
            {
                principal = _jwtService.GetPrincipal(token);
            }
            catch (Exception ex) when (ex is SecurityTokenException or ArgumentException or SecurityException)
            {
                // Malformed, wrongly signed or otherwise invalid access token.
                return Unauthorized();
            }

            AuthResponse response;
            try
            {
                response = await _authService.ValidateToken(principal, refreshToken);
            }
            catch (InvalidOperationException)
            {
                // Unknown user, wrong or expired refresh token: the user has to sign in again.
                return Unauthorized();
            }

            _cookieService.SetAuthCookies(response.token, response.refreshToken);
            response.token = "";
            response.refreshToken = "";
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("account-deactivate/{userID}")]
        [ProducesResponseType(typeof(IdentityResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeactivateAccount(Guid userID)
        {
            IdentityResult result = await _authService.DeactivateAccount(userID);
            if (result.Succeeded)
            {
                return Ok(result);
            }
            return ApiErrors.FromIdentity(HttpContext, result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("account-reactivate/{userID}")]
        [ProducesResponseType(typeof(IdentityResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ReactivateAccount(Guid userID)
        {
            IdentityResult result = await _authService.ReactivateAccount(userID);
            if (result.Succeeded)
            {
                return Ok(result);
            }
            return ApiErrors.FromIdentity(HttpContext, result);
        }

        // Body is a JSON string, e.g. "user@example.com".
        [AllowAnonymous]
        [HttpPost("email-confirm-request")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RequestEmailConfirmation([FromBody] string email)
        {
            await _authService.SendEmailConfirmation(email);
            return Ok();
        }

        [AllowAnonymous]
        [HttpPost("email-confirm")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailRequest request)
        {
            IdentityResult result = await _authService.ConfirmEmail(request.email, request.token);
            if (result.Succeeded)
            {
                return Ok();
            }
            return ApiErrors.FromIdentity(HttpContext, result);
        }
    }
}
