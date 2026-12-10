using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.ProductDTO
{
    public class ProductSearchRequest
    {
        public string? SearchTerm { get; set; }
        public bool PriceDescending { get; set; } = false;
    }
}
