using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServiceContracts;
using ServiceContracts.DTOs.AuthDTO;
using ServiceContracts.Enums;
using ServiceContracts.Helper;
using System.Security.Claims;

namespace Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;
        private readonly ApplicationDbContext _dbContext;
        private readonly ICookieService _cookieService;

        public AuthService(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, SignInManager<ApplicationUser> signInManager, IJwtService jwtService, IConfiguration configuration, IEmailService emailService, ApplicationDbContext dbContext, ICookieService cookieService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _configuration = configuration;
            _emailService = emailService;
            _cookieService = cookieService;
            _dbContext = dbContext;
        }

        public async Task SendEmailConfirmation(string email)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return;
            }
            if (user.EmailConfirmed)
            {
                return;
            }
            string emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            string link = $"https://localhost:7267/api/Auth/email-confirm/{email}/{emailToken}";
            string emailID = await _emailService.SendEmailConfirmLink(user, email, link);
        }
        public async Task<IdentityResult> ConfirmEmail(string email, string token)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);
            if(user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Error! Failed To Confirm Email" });
            }
            return await _userManager.ConfirmEmailAsync(user, token);
        }
        public async Task ForgotPassword(string email)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);
            if(user  == null)
            {
                throw new InvalidOperationException("Error! Failed to Recover Account");
            }
            string passwordResetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            string link = $"https://localhost:7267/password-reset/api/Auth/{user.Email}/{passwordResetToken}";
            string emailID = await _emailService.SendPasswordRestLink(user, email, link);
        }
        public async Task<IdentityResult> ResetPassword(PasswordResetRequest request)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(request.email);
            if(user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Password reset failed." });
            }
            IdentityResult result = await _userManager.ResetPasswordAsync(user, request.token, request.newPassword);
            return result;
        }
        public async Task<AuthResponse> SignIn(SignInRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Please fill all required fields correctly");
            }
            SignInResult result = await _signInManager.PasswordSignInAsync(request.email, request.password, isPersistent: false, lockoutOnFailure: true);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Error! Failed To Sign-in");
            }
            ApplicationUser? user = await _userManager.FindByEmailAsync(request.email);
            if(user == null)
            {
                throw new InvalidOperationException("Error! User Could Not be Found");
            }
            string? role = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
            if(role == null)
            {
                throw new InvalidOperationException("Error! User Has No Active Roles");
            }
            user.refreshToken = _jwtService.GenerateRefreshToken();
            user.refreshTokenExpirationTime = DateTime.UtcNow.AddDays(int.Parse(_configuration["RefreshToken:EXPIRATION_DAYS"]!));

            await _userManager.UpdateAsync(user);
            AuthResponse response =  _jwtService.GenerateAccessToken(user, role);

            _cookieService.SetAuthCookies(response.token, user.refreshToken);
            response.token = "";
            return response;
        }
        public async Task SignOut()
        {
            await _signInManager.SignOutAsync();
            _cookieService.DeleteAuthCookie();
        }
        public async Task<IdentityResult> SignUp(UserAddRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Please fill all required fields correctly");
            }
            ApplicationUser user = request.ConvertToApplicationUser();
            user.isActive = true;

            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            IdentityResult result = await _userManager.CreateAsync(user, request.password);
            IdentityResult roleResult = await AddToRole(user, request.role);

            if (!result.Succeeded || !roleResult.Succeeded)
            {
                throw new InvalidOperationException("Error! Failed to create Account");
            }
            await transaction.CommitAsync();
            return result;
        }
        public async Task<IdentityResult> AddToRole(ApplicationUser user, string role)
        {
            ApplicationRole? exists = await _roleManager.FindByNameAsync(role);
            return await _userManager.AddToRoleAsync(user, role);
        }
        public async Task<IdentityResult> CreateRole(string role)
        {
            if(role != Roles.Customer.ToString() && role != Roles.Admin.ToString())
            {
                throw new ArgumentException("Error! System Only Supports Customer And Admin Roles");
            }
            ApplicationRole? duplicate = await _roleManager.FindByNameAsync(role);
            if(duplicate != null)
            {
                throw new InvalidOperationException("Role Already Exists");
            }
            return await _roleManager.CreateAsync(new ApplicationRole { Name = role });
        }
        public async Task<IdentityResult> ChangePassword(string userID, string oldPassword, string newPassword)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(userID);
            if(user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "Error! Failed To Change Password" });
            }
            return await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);
        }
        public async Task<AuthResponse> ValidateToken(ClaimsPrincipal principal, string refreshToken)
        {
            string? id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            string? role = principal.FindFirstValue(ClaimTypes.Role);

            if(id == null || role == null)
            {
                throw new InvalidOperationException("Error! Failed To Validate Token");
            }
            ApplicationUser? user = await _userManager.FindByIdAsync(id);
            if(user == null)
            {
                throw new InvalidOperationException("Error! Failed To Validate Token");
            }
            if(refreshToken != user.refreshToken || user.refreshTokenExpirationTime < DateTime.UtcNow)
            {
                throw new InvalidOperationException("Error! Refresh Token has expired. Please sign in");
            }
            AuthResponse response = _jwtService.GenerateAccessToken(user, role);
            response.refreshToken = refreshToken;
            response.expiresAt = user.refreshTokenExpirationTime;

            return response;
        }
        public async Task<IdentityResult> DeactivateAccount(Guid userID)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(userID.ToString());
            if(user == null)
            {
                throw new InvalidOperationException("Error! Failed To Deactivate Account");
            }
            user.isActive = false;
            IdentityResult result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Error! Failed To Re-Activate Account");
            }
            return result;
        }
        public async Task<IdentityResult> ReactivateAccount(Guid userID)
        {
            ApplicationUser? user = await _userManager.FindByIdAsync(userID.ToString());
            if (user == null)
            {
                throw new InvalidOperationException("Error! Failed To Re-Activate Account");
            }
            user.isActive = true;
            IdentityResult result = await _userManager.SetLockoutEndDateAsync(user, null);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Error! Failed To Re-Activate Account");
            }
            return result;
        }
    }
}
