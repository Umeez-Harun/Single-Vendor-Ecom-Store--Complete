using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.CartDTO
{
    public class CartItemResponse
    {
        public Guid id { get; set; }
        public Guid cartID { get; set; }
        public Guid productVariantID { get; set; }
        public int quantity { get; set; }
        public string? imageUrl { get; set; }

    }
    public static class CartItemExtensions
    {
        public static CartItemResponse ConvertToCartItemResponse(this CartItem item)
        {
            return new CartItemResponse
            {
                id = item.id,
                cartID = item.cartID,
                productVariantID = item.productVariantID,
                quantity = item.quantity,
                imageUrl = item.variant?.product?.images.FirstOrDefault()?.imageUrl
            };
        }
    }
    
}
