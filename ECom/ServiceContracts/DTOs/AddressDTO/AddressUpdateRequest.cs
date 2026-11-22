using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.AddressDTO
{
    public class AddressUpdateRequest
    {
        [StringLength(100)]
        public string? fullName { get; set; }

        [StringLength(16)]
        [RegularExpression(@"^\+\d{9,15}$", ErrorMessage = "Phone number must be in international format, e.g. +254712345678")]
        public string? phoneNo { get; set; }

        [StringLength(200)]
        public string? street { get; set; }

        [StringLength(50)]
        public string? city { get; set; }

        [StringLength(50)]
        public string? postalCode { get; set; }

        [StringLength(50)]
        public string? country { get; set; } 
    }
}
