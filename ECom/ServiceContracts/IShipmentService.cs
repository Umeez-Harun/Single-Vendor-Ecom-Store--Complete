using Entities;
using ServiceContracts.DTOs.AddressDTO;
using ServiceContracts.DTOs.ShippingDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IShipmentService
    {
        Task<ShipmentResponse> CreateShipment(Guid orderID, AddressResponse address);
        Task<ShipmentResponse?> GetShipmentByID(Guid shipmentID);
        Task<ShipmentResponse?> GetShipmentByOrderID(Guid? userID, Guid? guestID,Guid orderID);
        Task<ShipmentResponse?> GetShipmentByTrackingNo(string trackingNo);
        Task<ShipmentResponse> UpdateShipmentStatus(Guid shipmentID);
    }
}
