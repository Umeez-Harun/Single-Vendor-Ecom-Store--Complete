using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.VariantDTO
{
    public class VariantResponse
    {
        public Guid id { get; set; }
        public Guid productID { get; set; }
        public string size { get; set; } = string.Empty;
        public string color { get; set; } = string.Empty;
        public int stock { get; set; }
    }

    public static class VariantExtensions
    {
        public static VariantResponse ConvertToVariantResponse(this ProductVariant variant)
        {
            return new VariantResponse
            {
                id = variant.id,
                productID = variant.productID,
                size = variant.size,
                color = variant.color,
                stock = variant.stock,
            };
        }
    }
}
