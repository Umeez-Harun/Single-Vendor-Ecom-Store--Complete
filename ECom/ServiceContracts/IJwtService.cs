using Entities;
using ServiceContracts.DTOs.AuthDTO;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace ServiceContracts
{
    public interface IJwtService
    {
        AuthResponse GenerateAccessToken(ApplicationUser user, string role);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipal(string token);
    }
}
