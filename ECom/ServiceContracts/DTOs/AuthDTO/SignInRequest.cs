using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.AuthDTO
{
    public class SignInRequest
    {
        [EmailAddress]
        [Required]
        public string email { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Required]
        public string password { get; set; } = string.Empty;
    }
}
