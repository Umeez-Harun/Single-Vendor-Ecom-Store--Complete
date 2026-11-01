using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.AuthDTO
{
    public class PasswordChangeRequest
    {
        [Required]
        [DataType(DataType.Password)]
        public string oldPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string newPassword { get; set; } = string.Empty;
    }
}
