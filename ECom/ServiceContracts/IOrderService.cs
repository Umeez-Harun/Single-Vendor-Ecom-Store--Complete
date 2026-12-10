using ServiceContracts.DTOs.OrderDTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IOrderService
    {
        Task<OrderResponse> PlaceOrder(Guid? userID, Guid? guestID, OrderAddRequest request);
        Task<OrderResponse?> GetOrderByID(Guid orderID);
        Task<OrderResponse?> GetMyOrderByID(Guid? userID, Guid? guestID, Guid orderID);
        Task<List<OrderResponse>> GetMyOrders(Guid? userID, Guid? guestID, int page, OrderStatus? status);
        Task<List<OrderResponse>> GetAllOrders(int page, OrderStatus? status);
        Task<OrderResponse> CancelOrder(Guid? userID, Guid? guestID,Guid orderID);
        Task<OrderResponse> UpdateOrderStatus(Guid orderID);
        Task<OrderResponse> MarkOrderAsFailed(Guid orderID);
        Task<List<OrderResponse>> GetOrderByEmail(string email, int page);
    }
}
