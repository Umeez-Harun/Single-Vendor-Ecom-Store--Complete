using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.VariantDTO
{
    public class VariantAddRequest
    {
        [Required]
        public Guid productID { get; set; }

        [Required]
        [StringLength(3)]
        public string size { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string color { get; set; } = string.Empty;

        [Required]
        [Range(0, 10000)]
        public int stock { get; set; }

        public ProductVariant ConvertToVariant()
        {
            return new ProductVariant
            {
                productID = productID,
                size = size,
                color = color,
                stock = stock,
            };
        }
    }
}
