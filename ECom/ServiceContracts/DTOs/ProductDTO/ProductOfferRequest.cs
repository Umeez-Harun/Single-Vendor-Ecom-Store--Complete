using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.ProductDTO
{
    public class ProductOfferRequest
    {
        [Required]
        [Range(0.01, int.MaxValue)]
        public decimal? salePrice { get; set; }

        [Required]
        public DateOnly? offerStart { get; set; }

        [Required]
        public DateOnly? offerEnd { get; set; }
    }
}
