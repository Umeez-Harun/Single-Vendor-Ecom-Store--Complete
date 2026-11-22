using Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;


namespace ServiceContracts.DTOs.ImageDTO
{
    public class ImageAddRequest
    {
        [Required]
        public Guid productID { get; set; }

        [Required]
        public IFormFile image { get; set; } = null!;

        [Required]
        public bool isPrimary { get; set; }

        public ProductImage ConvertToImage()
        {
            return new ProductImage
            {
                productID = productID,
                isPrimary = isPrimary,
            };
        }
    }
}
