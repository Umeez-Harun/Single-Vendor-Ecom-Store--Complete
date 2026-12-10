using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ServiceContracts;
using ServiceContracts.DTOs.AuthDTO;
using ServiceContracts.Enums;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("Auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;
        public AuthController( IAuthService authService,IJwtService jwtService)
        {
            _authService = authService;
            _jwtService = jwtService;
        }

        [AllowAnonymous]
        [HttpPost("sign-up")]
        public async Task<IActionResult> SignUp(UserAddRequest request)
        {
            IdentityResult response = await _authService.SignUp(request);
            if (response.Succeeded)
            {
                return NoContent();
            }
            return BadRequest(response.Errors);
        }

        [AllowAnonymous]
        [HttpPost("sign-in")]
        public async Task<IActionResult> SignIn(SignInRequest request)
        {
            AuthResponse response = await _authService.SignIn(request);
            return Ok(response);
        }

        [Authorize]
        [HttpGet("sign-out")]
        public async Task<IActionResult> Logout()
        {
            await _authService.SignOut();
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("role/create/{role}")]
        public async Task<IActionResult> CreateRole(string role)
        {
            IdentityResult result = await _authService.CreateRole(role);
            if (result.Succeeded)
            {
                return Ok();
            }
            return BadRequest(result.Errors);
        }
        [AllowAnonymous]
        [HttpPost("password-forgot")]
        public async Task<IActionResult> RequestPasswordReset([FromBody] string email)
        {
            await _authService.ForgotPassword(email);
            return Ok();
        }

        [AllowAnonymous]
        [HttpPost("password-reset")]
        public async Task<IActionResult> ResetPassword(PasswordResetRequest request)
        {
            IdentityResult result = await _authService.ResetPassword(request);
            if (result.Succeeded)
            {
                return Ok();
            }
            return BadRequest(result.Errors);
        }

        [Authorize]
        [HttpPost("password-change")]
        public async Task<IActionResult> ChangePassword(PasswordChangeRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userID == null)
            {
                return Unauthorized();
            }
            IdentityResult result = await _authService.ChangePassword(userID, request.oldPassword, request.newPassword);
            if (result.Succeeded)
            {
                return Ok();
            }
            return BadRequest(result.Errors);
        }

        [AllowAnonymous]
        [HttpPost("token-generate")]
        public async Task<IActionResult> GenerateToken(TokenRequest request)
        {
            AuthResponse response = await _authService.ValidateToken(_jwtService.GetPrincipal(request.token), request.refreshToken);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("account-deactivate/{userID}")]
        public async Task<IActionResult> DeactivateAccount(Guid userID)
        {
            IdentityResult result = await _authService.DeactivateAccount(userID);
            if (result.Succeeded)
            {
                return Ok(result);
            }
            return BadRequest(result.Errors);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("account-reactivate/{userID}")]
        public async Task<IActionResult> ReactivateAccount(Guid userID)
        {
            IdentityResult result = await _authService.ReactivateAccount(userID);
            if (result.Succeeded)
            {
                return Ok(result);
            }
            return BadRequest(result.Errors);
        }

        [AllowAnonymous]
        [HttpPost("email-confirm-request")]
        public async Task<IActionResult> RequestEmailConfirmation([FromBody] string email)
        {
            await _authService.SendEmailConfirmation(email);
            return Ok();
        }

        [AllowAnonymous]
        [HttpPost("email-confirm")]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailRequest request)
        {
            IdentityResult result = await _authService.ConfirmEmail(request.email, request.token);
            if (result.Succeeded)
            {
                return Ok();
            }
            return BadRequest(result.Errors);
        }
    }
}
