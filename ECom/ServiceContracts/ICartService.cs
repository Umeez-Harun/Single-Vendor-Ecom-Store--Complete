using ServiceContracts.DTOs.CartDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface ICartService
    {
        Task<CartResponse> CreateCart(Guid? userID, Guid? guestID);
        Task<CartResponse> AddToCart(Guid variantID, Guid? userID, Guid? guestID, int quantity);
        Task<CartResponse?> GetCart(Guid? userID, Guid? guestID);
        Task<CartResponse> ClearCart(Guid? userID, Guid? guestID);
        Task<CartResponse> RemoveFromCart(Guid? userID, Guid? guestID, Guid itemID);
        Task<CartResponse> UpdateCart(Guid? userID, Guid? guestID, Guid itemID, int newQuantity);
        Task<decimal> ValidateCart(Guid? userID, Guid? guestID);
    }
}
