using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts.DTOs.AddressDTO;
using ServiceContracts.DTOs.OrderDTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.ShippingDTO
{
    public class ShipmentResponse
    {
        public Guid id { get; set; }
        public Guid orderID { get; set; }
        public Guid addressID { get; set; }    
        public string? carrier { get; set; } = string.Empty;   
        public string? trackingNo { get; set; } = string.Empty;
        public string status { get; set; } = string.Empty;  
        public decimal cost { get; set; }
        public DateOnly? shippedAt { get; set; }
        public DateOnly? deliveredAt { get; set; }
        public OrderResponse? order { get; set; }
        public AddressResponse? address {  get; set; }
    }

    public static class ShipmentExtension
    {
        public static ShipmentResponse ConvertToShipmentResponse(this Shipment shipment)
        {
            return new ShipmentResponse
            {
                id = shipment.id,
                orderID = shipment.orderID,
                addressID = shipment.addressID,
                carrier = shipment.carrier,
                trackingNo = shipment.trackingNo,
                status = shipment.status,
                cost = shipment.cost,
                shippedAt = shipment.shippedAt,
                deliveredAt = shipment.deliveredAt,
                order = shipment.order?.ConvertToOrderResponse(),
                address = shipment.address?.ConvertToAddressResponse()
            };
        }
    }
}
