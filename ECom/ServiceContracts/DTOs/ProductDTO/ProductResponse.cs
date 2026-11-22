using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts.DTOs.ImageDTO;
using ServiceContracts.DTOs.VariantDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.ProductDTO
{
    public class ProductResponse
    {
        public Guid id { get; set; }   
        public string name { get; set; } = string.Empty;     
        public string description { get; set; } = string.Empty;      
        public decimal unitPrice { get; set; }       
        public decimal wholeSalePrice { get; set; }       
        public decimal? salePrice { get; set; }       
        public DateOnly? offerStart { get; set; }
        public DateOnly? offerEnd { get; set; }
        public Guid categoryID { get; set; }
        public List<VariantResponse> variants { get; set; } = new List<VariantResponse>();
        public List<ImageResponse> images { get; set; } = new List<ImageResponse>();
    }

    public static class ProductExtension
    {
        public static ProductResponse ConvertToProductResponse(this Product product)
        {
            return new ProductResponse
            {
                id = product.id,
                name = product.name,
                description = product.description,
                unitPrice = product.unitPrice,
                wholeSalePrice = product.wholeSalePrice,
                salePrice = product.salePrice,
                offerStart = product.offerStart,
                offerEnd = product.offerEnd,
                categoryID = product.categoryID,
                variants = product.variants.Select(temp => temp.ConvertToVariantResponse()).ToList(),
                images = product.images.Select(temp => temp.ConvertToImageResponse()).ToList()
            };
        }
    }
}
