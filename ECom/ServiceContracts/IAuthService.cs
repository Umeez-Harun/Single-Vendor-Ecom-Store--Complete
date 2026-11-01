using Entities;
using Microsoft.AspNetCore.Identity;
using ServiceContracts.DTOs.AuthDTO;
using System.Security.Claims;

namespace ServiceContracts
{
    public interface IAuthService
    {
        Task<IdentityResult> SignUp(UserAddRequest request);
        Task<AuthResponse> SignIn(SignInRequest request);
        Task SignOut();
        Task<IdentityResult> ConfirmEmail(string email, string token);
        Task SendEmailConfirmation(string email);
        Task ForgotPassword(string email);
        Task<IdentityResult> ResetPassword(PasswordResetRequest request);
        Task<IdentityResult> ChangePassword(string userID, string oldPassword, string newPassword);
        Task<IdentityResult> AddToRole(ApplicationUser user, string role);
        Task<IdentityResult> CreateRole(string role);
        Task<AuthResponse> ValidateToken(ClaimsPrincipal principal, string refreshToken);

        Task<IdentityResult> DeactivateAccount(Guid userID);
        Task<IdentityResult> ReactivateAccount(Guid userID);
    }
}
