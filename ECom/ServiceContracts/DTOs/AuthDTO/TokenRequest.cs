using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.AuthDTO
{
    public class TokenRequest
    {
        public string token { get; set; } = string.Empty;
        public string refreshToken { get; set; } = string.Empty;
    }
}
