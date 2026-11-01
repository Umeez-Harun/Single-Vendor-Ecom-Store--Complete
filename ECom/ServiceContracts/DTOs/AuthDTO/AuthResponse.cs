using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.AuthDTO
{
    public class AuthResponse
    {
        public string email {  get; set; } = string.Empty;
        public string token { get; set; } = string.Empty;
        public string refreshToken { get; set; } = string.Empty;
        public string role { get; set; } = string.Empty;
        public DateTime expiresAt { get; set; }
    }
}
