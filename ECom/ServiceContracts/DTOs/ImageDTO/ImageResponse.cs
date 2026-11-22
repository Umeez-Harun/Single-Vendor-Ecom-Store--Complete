using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.ImageDTO
{
    public class ImageResponse
    {
        public Guid id { get; set; }
        public Guid productID { get; set; }
        public string imageUrl { get; set; } = string.Empty;
        public bool isPrimary { get; set; }
    }

    public static class ImageExtensions
    {
        public static ImageResponse ConvertToImageResponse(this ProductImage image)
        {
            return new ImageResponse
            {
                id = image.id,
                productID = image.productID,
                imageUrl = image.imageUrl,
                isPrimary = image.isPrimary,
            };
        }
    }
}
