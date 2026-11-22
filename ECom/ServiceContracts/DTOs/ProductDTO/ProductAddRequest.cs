using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.ProductDTO
{
    public class ProductAddRequest
    {
        [Required]
        public string name { get; set; } = string.Empty;

        [Required]
        public string description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, int.MaxValue)]
        public decimal unitPrice { get; set; }

        [Required]
        [Range(0.01, int.MaxValue)]
        public decimal wholeSalePrice { get; set; }

        [Required]
        public Guid categoryID { get; set; }

        public Product ConvertToProduct()
        {
            return new Product
            {
                name = name,
                description = description,
                unitPrice = unitPrice,
                wholeSalePrice = wholeSalePrice,
                categoryID = categoryID
            };
        }
    }
}
