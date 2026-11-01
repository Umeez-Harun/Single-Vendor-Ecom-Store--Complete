using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.AuthDTO
{
    public class PasswordResetRequest
    {
        [Required]
        [EmailAddress]
        public string email { get; set; } = string.Empty;

        [Required]
        public string token { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        public string newPassword { get; set; } = string.Empty;
    }
}
