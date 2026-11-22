using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.ShippingDTO
{
    public class ShipmentAddRequest
    {
        [Required]
        public Guid orderID { get; set; }

        [Required]
        public Guid addressID { get; set; }

        public Shipment ConvertToShipment()
        {
            return new Shipment
            {
                orderID = orderID,
                addressID = addressID,
            };
        }
    }
}
