using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.AuthDTO
{
    public class UserAddRequest
    {
        [Required]
        public string firstName { get; set; } = string.Empty;

        [Required]
        public string lastName { get; set; } = string.Empty;

        [EmailAddress]
        [Required]
        public string email { get; set; } = string.Empty;

        [Required]
        public string role { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Required]
        public string password {  get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Required]
        public string confirmPassword { get; set; } = string.Empty;

        public ApplicationUser ConvertToApplicationUser()
        {
            return new ApplicationUser
            {
                firstName = firstName,
                lastName = lastName,
                Email = email,
                UserName = email
            };
        }
    }
}
