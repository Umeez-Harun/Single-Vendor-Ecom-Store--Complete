using Entities;
using ServiceContracts.DTOs.AddressDTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.OrderDTO
{
    public class OrderAddRequest
    {
        public string? coupon { get; set; }

        [Required]
        public string guestEmail { get; set; } = string.Empty;

        [Required]
        public DeliveryMethod delivery { get; set; }
        public Guid? addressID { get; set; }
        public AddressAddRequest? address { get; set; }

        public Order ConvertToOrder()
        {
            return new Order
            {
                guestEmail = guestEmail,
                deliveryMethod = delivery.ToString(),
            };
        }
    }
}
