using Entities;
using ServiceContracts.DTOs.VariantDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.CartDTO
{
    public class CartResponse
    {
        public Guid id { get; set; }
        public Guid? userID { get; set; }
        public Guid? guestID { get; set; }
        public List<CartItemResponse> items { get; set; } = new List<CartItemResponse>();

    }

    public static class CartExtensions
    {
        public static CartResponse ConvertToCartResponse(this Cart cart)
        {
            return new CartResponse
            {
                id = cart.id,
                userID = cart.userID,
                guestID = cart.guestID,
                items = cart.cartItems.Select(temp => temp.ConvertToCartItemResponse()).ToList()
            };
        }
    }
}
