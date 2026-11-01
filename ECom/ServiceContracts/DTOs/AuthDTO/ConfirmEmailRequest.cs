using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.AuthDTO
{
    public class ConfirmEmailRequest
    {
        [Required]
        [EmailAddress]
        public string email {  get; set; } = string.Empty;

        [Required]
        public string token { get; set; } = string.Empty;
    }
}
