using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts.DTOs.PaymentDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.OrderDTO
{
    public class OrderResponse
    {
        public Guid id { get; set; }
        public Guid? userID { get; set; }
        public string status { get; set; } = string.Empty;
        public string deliveryMethod { get; set; } = string.Empty;
        public decimal subTotal { get; set; }
        public decimal? discountAmount { get; set; }
        public decimal totalAmount { get; set; }
        public Guid? couponID { get; set; }
        public Guid? guestID { get; set; }
        public string? paymentUrl { get; set; }
        public List<OrderItemResponse> items { get; set; } = new List<OrderItemResponse>();
        public PaymentResponse? payment { get; set; }
    }

    public static class OrderExtensions
    {
        public static OrderResponse ConvertToOrderResponse(this Order order)
        {
            return new OrderResponse
            {
                id = order.id,
                userID = order.userID,
                status = order.status,
                deliveryMethod = order.deliveryMethod,
                subTotal = order.subTotal,
                discountAmount = order.discountAmount,
                totalAmount = order.totalAmount,
                couponID = order.couponID,
                guestID = order.guestID,
                items = order.orderItems.Select(temp => temp.ConvertToOrderResponse()).ToList(),
                payment = order.payment?.ConvertToPaymentResponse()
            };
        }
    }
}
