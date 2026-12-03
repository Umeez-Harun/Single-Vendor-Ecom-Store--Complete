using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts.DTOs.OrderDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.PaymentDTO
{
    public class PaymentResponse
    {
        public Guid id { get; set; }
        public Guid orderID { get; set; }

        [Precision(18, 2)]
        public decimal amount { get; set; }

        [StringLength(50)]
        public string paymentMethod { get; set; } = string.Empty;

        [StringLength(50)]
        public string status { get; set; } = string.Empty;
        public DateTime date { get; set; }

        [StringLength(50)]
        public string transaction { get; set; } = string.Empty;
        public OrderResponse? order {  get; set; }
    }
    public static class PaymentExtension
    {
        public static PaymentResponse ConvertToPaymentResponse(this Payment payment)
        {
            return new PaymentResponse
            {
                id = payment.id,
                orderID = payment.orderID,
                amount = payment.amount,
                paymentMethod = payment.paymentMethod,
                status = payment.status,
                date = payment.date,
                transaction = payment.transaction,
                order = payment.order.ConvertToOrderResponse()
            };
        }
    }
}
