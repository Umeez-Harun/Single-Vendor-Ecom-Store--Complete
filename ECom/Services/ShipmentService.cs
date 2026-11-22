using brevo_csharp.Model;
using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.OrderDTO;
using ServiceContracts.DTOs.ShippingDTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Services
{
    public class ShipmentService : IShipmentService
    {
        private readonly ApplicationDbContext _dbContext;
        public ShipmentService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ShipmentResponse> CreateShipment(Guid orderID, Address address)
        {
            Shipment shipment = new Shipment();
            shipment.orderID = orderID;

            shipment.cost = await GetShipmentCost(address);
            shipment.addressID = address.id;

            shipment.trackingNo = generateTrackingNo();
            shipment.status = ShipmentStatus.Pending.ToString();
            shipment.carrier = "None";

            await _dbContext.Shipment.AddAsync(shipment);
            await _dbContext.SaveChangesAsync();

            return shipment.ConvertToShipmentResponse();

        }
        public string generateTrackingNo()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Range(0, 10)
                .Select(x => chars[RandomNumberGenerator.GetInt32(chars.Length)])
                .ToArray());
        }
        public async Task<decimal> GetShipmentCost(Address address)
        {
            if(string.Equals(address.country, Country.Kenya.ToString(), StringComparison.OrdinalIgnoreCase) && string.Equals(address.city, "Mombasa", StringComparison.OrdinalIgnoreCase))
            {
                return await _dbContext.StoreSettings.Select(temp => temp.shippingWithinCity).FirstOrDefaultAsync();
            }
            else if(string.Equals(address.country, Country.Kenya.ToString() , StringComparison.OrdinalIgnoreCase) && !string.Equals(address.city, "Mombasa", StringComparison.OrdinalIgnoreCase))
            {
                return await _dbContext.StoreSettings.Select(temp => temp.shippingWithinCountry).FirstOrDefaultAsync();
            }
            else if(string.Equals(address.country, Country.Tanzania.ToString(), StringComparison.OrdinalIgnoreCase) || string.Equals(address.country, Country.Uganda.ToString(), StringComparison.OrdinalIgnoreCase) || string.Equals(address.country, Country.Ethiopia.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return await _dbContext.StoreSettings.Select(temp => temp.shippingOutsideCountry).FirstOrDefaultAsync();
            }
            else
            {
                throw new InvalidOperationException("Error! We Do not Ship Outside of these 4 regions");
            }
        }
        public async Task<ShipmentResponse?> GetShipmentByID(Guid shipmentID)
        {
            return await _dbContext.Shipment
            .AsNoTracking().Where(temp => temp.id == shipmentID)
            .Select(temp => new ShipmentResponse
            {
                id = temp.id,
                orderID = temp.orderID,
                addressID = temp.addressID,
                trackingNo = temp.trackingNo,
                carrier = temp.carrier,
                cost = temp.cost,
                status = temp.status,

            order = new OrderResponse
            {
                id = temp.order.id,
                userID = temp.order.userID,
                guestID = temp.order.guestID,
                status = temp.order.status,
                subTotal = temp.order.subTotal,
                discountAmount = temp.order.discountAmount,
                totalAmount = temp.order.totalAmount,

                items = temp.order.orderItems.Select(item => new OrderItemResponse
                {
                    id = item.id,
                    orderID = item.orderID,
                    productName = item.productName,
                    productVariantID = item.productVariantID,
                    size = item.size,
                    color = item.color,
                    quantity = item.quantity,
                    unitPrice = item.unitPrice,
                    image = item.productVariant == null ? null :
                        item.productVariant.product.images
                            .Where(image => image.isPrimary)
                            .Select(image => image.imageUrl)
                            .FirstOrDefault()
                }).ToList()
            }
            })
            .FirstOrDefaultAsync();
        }
        public async Task<ShipmentResponse?> GetShipmentByOrderID(Guid? userID, Guid? guestID, Guid orderID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            return await _dbContext.Shipment
            .AsNoTracking().Where(temp => temp.orderID == orderID && temp.order.userID == userID && temp.order.guestID == guestID)
            .Select(temp => new ShipmentResponse
            {
                id = temp.id,
                orderID = temp.orderID,
                addressID = temp.addressID,
                trackingNo = temp.trackingNo,
                carrier = temp.carrier,
                cost = temp.cost,
                status = temp.status,

                order = new OrderResponse
                {
                    id = temp.order.id,
                    userID = temp.order.userID,
                    guestID = temp.order.guestID,
                    status = temp.order.status,
                    subTotal = temp.order.subTotal,
                    discountAmount = temp.order.discountAmount,
                    totalAmount = temp.order.totalAmount,

                    items = temp.order.orderItems.Select(item => new OrderItemResponse
                    {
                        id = item.id,
                        orderID = item.orderID,
                        productName = item.productName,
                        productVariantID = item.productVariantID,
                        size = item.size,
                        color = item.color,
                        quantity = item.quantity,
                        unitPrice = item.unitPrice,
                        image = item.productVariant == null ? null :
                            item.productVariant.product.images
                                .Where(image => image.isPrimary)
                                .Select(image => image.imageUrl)
                                .FirstOrDefault()
                    }).ToList()
                }
            })
            .FirstOrDefaultAsync();
        }
        public async Task<ShipmentResponse?> GetShipmentByTrackingNo(string trackingNo)
        {
            if(string.IsNullOrWhiteSpace(trackingNo))
            {
                throw new ArgumentException("Please enter Tracking Number");
            }
            trackingNo = trackingNo.Trim();
            return await _dbContext.Shipment
            .AsNoTracking().Where(temp => temp.trackingNo == trackingNo)
            .Select(temp => new ShipmentResponse
            {
                id = temp.id,
                orderID = temp.orderID,
                addressID = temp.addressID,
                trackingNo = temp.trackingNo,
                carrier = temp.carrier,
                cost = temp.cost,
                status = temp.status,

                order = new OrderResponse
                {
                    id = temp.order.id,
                    userID = temp.order.userID,
                    guestID = temp.order.guestID,
                    status = temp.order.status,
                    subTotal = temp.order.subTotal,
                    discountAmount = temp.order.discountAmount,
                    totalAmount = temp.order.totalAmount,

                    items = temp.order.orderItems.Select(item => new OrderItemResponse
                    {
                        id = item.id,
                        orderID = item.orderID,
                        productName = item.productName,
                        productVariantID = item.productVariantID,
                        size = item.size,
                        color = item.color,
                        quantity = item.quantity,
                        unitPrice = item.unitPrice,
                        image = item.productVariant == null ? null :
                            item.productVariant.product.images
                                .Where(image => image.isPrimary)
                                .Select(image => image.imageUrl)
                                .FirstOrDefault()
                    }).ToList()
                }
            })
            .FirstOrDefaultAsync();
        }
        public async Task<ShipmentResponse> UpdateShipmentStatus(Guid shipmentID) //order status and shipment status should be synced and consistent
        {
            Shipment? shipment = await _dbContext.Shipment.FirstOrDefaultAsync(temp => temp.id == shipmentID);
            if (shipment == null)
            {
                throw new InvalidOperationException("Error! Shipment Not Found");
            }
            Dictionary<ShipmentStatus, ShipmentStatus> allowedTransitions = new()
            {
                { ShipmentStatus.Processing, ShipmentStatus.Shipped },
                { ShipmentStatus.Shipped, ShipmentStatus.Delivered }
            };
            if (!Enum.TryParse(shipment.status, true, out ShipmentStatus currentStatus) || !allowedTransitions.TryGetValue(currentStatus, out ShipmentStatus nextStatus))
            {
                throw new InvalidOperationException("Error! Shipment Status Cannot Be Updated");
            }
            shipment.status = nextStatus.ToString();
            shipment.updatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return shipment.ConvertToShipmentResponse();
        }
    }
}
