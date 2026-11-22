using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.AddressDTO
{
    public class AddressAddRequest
    {

        [Required]
        [StringLength(100)]
        public string fullName { get; set; } = string.Empty;

        [Required]
        [StringLength(16)]
        [RegularExpression(@"^\+\d{9,15}$", ErrorMessage = "Phone number must be in international format, e.g. +254712345678")]
        public string phoneNo { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string street { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string city { get; set; } = string.Empty;

        [StringLength(50)]
        public string? postalCode { get; set; }

        [Required]
        [StringLength(50)]
        public string country { get; set; } = string.Empty;

        public Address ConvertToAddress()
        {
            return new Address
            {
                fullName = fullName,
                phoneNo = phoneNo,
                street = street,
                city = city,
                postalCode = postalCode,
                country = country
            };
        }
    }
}
