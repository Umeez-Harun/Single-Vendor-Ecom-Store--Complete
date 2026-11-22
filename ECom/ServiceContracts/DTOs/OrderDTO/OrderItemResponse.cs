using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.OrderDTO
{
    public class OrderItemResponse
    {
        public Guid id { get; set; }
        public Guid orderID { get; set; }
        public Guid productVariantID { get; set; }
        public string productName { get; set; } = string.Empty;
        public string size { get; set; } = string.Empty;
        public string color { get; set; } = string.Empty;
        public int quantity { get; set; }

        [Precision(18, 2)]
        public decimal unitPrice { get; set; }
        public string? image {  get; set; }
    }

    public static class OrderItemExtensions
    {
        public static OrderItemResponse ConvertToOrderResponse(this OrderItem item)
        {
            return new OrderItemResponse
            {
                id = item.id,
                orderID = item.orderID,
                productName = item.productName,
                productVariantID = item.productVariantID,
                size = item.size,
                color = item.color,
                quantity = item.quantity,
                unitPrice = item.unitPrice,
                image = item.productVariant?.product.images.Where(temp => temp.isPrimary).Select(temp => temp.imageUrl).FirstOrDefault()
            };
        }
    }
}
