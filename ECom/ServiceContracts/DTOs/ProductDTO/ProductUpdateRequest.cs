using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.ProductDTO
{
    public class ProductUpdateRequest
    {
        public string? name { get; set; } = string.Empty;
        public string? description { get; set; } = string.Empty;

        [Range(0.01, int.MaxValue)]
        public decimal? unitPrice { get; set; }

        [Range(0.01, int.MaxValue)]
        public decimal? wholeSalePrice { get; set; }
        public Guid? categoryID { get; set; }
    }
}
