using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.StoreSettingsDTO
{
    public class StoreAddRequest
    {
        [StringLength(100)]
        [Required]
        public string storeName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string email { get; set; } = string.Empty;

        [Required]
        [StringLength(16)]
        public string phoneNo { get; set; } = string.Empty;


        [StringLength(50)]
        public string country { get; set; } = string.Empty;

        [StringLength(50)]
        public string city { get; set; } = string.Empty;

        [Required]
        [Precision(18, 2)]
        public decimal shippingWithinCity { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal shippingWithinCountry { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal shippingOutsideCountry { get; set; }

        public StoreSettings ConvertToStoreSettings(StoreAddRequest request)
        {
            return new StoreSettings
            {
                storeName = storeName,
                email = email,
                phoneNo = phoneNo,
                country = country,
                city = city,
                shippingWithinCity = shippingWithinCity,
                shippingWithinCountry = shippingWithinCountry,
                shippingOutsideCountry = shippingOutsideCountry,
            };
        }
    }
}
