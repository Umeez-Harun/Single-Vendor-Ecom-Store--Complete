using brevo_csharp.Model;
using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.OrderDTO;
using ServiceContracts.DTOs.AddressDTO;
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

        public async Task<ShipmentResponse> CreateShipment(Guid orderID, AddressResponse address)
        {
            bool hasShipment = await _dbContext.Shipment.AnyAsync(temp => temp.orderID == orderID);
            if (hasShipment)
            {
                throw new InvalidOperationException("Order Has an existing shipment");
            }
            Shipment shipment = new Shipment();
            shipment.orderID = orderID;

            shipment.cost = await GetShipmentCost(address);
            shipment.addressID = address.id;

            shipment.trackingNo = GenerateTrackingNo();
            shipment.status = ShipmentStatus.Pending.ToString();
            shipment.carrier = "None";

            await _dbContext.Shipment.AddAsync(shipment);
            await _dbContext.SaveChangesAsync();

            return shipment.ConvertToShipmentResponse();

        }
        public string GenerateTrackingNo()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            string code = new string(Enumerable.Range(0, 10)
                .Select(x => chars[RandomNumberGenerator.GetInt32(chars.Length)])
                .ToArray());

            return "TRC-" + code;
        }
        public async Task<decimal> GetShipmentCost(AddressResponse address)
        {
            StoreSettings? setting = await _dbContext.StoreSettings.AsNoTracking().FirstOrDefaultAsync();
            if(setting == null)
            {
                throw new InvalidOperationException("Please configure the store settings to proceed");
            }

            string country = address.country.Trim();
            string city = address.city.Trim();

            if (string.Equals(country, Country.Kenya.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return string.Equals(city, "Mombasa", StringComparison.OrdinalIgnoreCase)
                    ? setting.shippingWithinCity
                    : setting.shippingWithinCountry;
            }

            if (string.Equals(country, Country.Tanzania.ToString(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(country, Country.Uganda.ToString(), StringComparison.OrdinalIgnoreCase)
                || string.Equals(country, Country.Ethiopia.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return setting.shippingOutsideCountry;
            }

            throw new InvalidOperationException("Error! We do not ship outside these 4 countries");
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
                shippedAt = temp.shippedAt,
                deliveredAt = temp.deliveredAt,

            address = new AddressResponse
            {
                id = temp.address.id,
                fullName = temp.address.fullName,
                phoneNo = temp.address.phoneNo,
                street = temp.address.street,
                city = temp.address.city,
                country = temp.address.country,
                postalCode = temp.address.postalCode,
            },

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
                shippedAt = temp.shippedAt,
                deliveredAt = temp.deliveredAt,

                address = new AddressResponse
                {
                    id = temp.address.id,
                    fullName = temp.address.fullName,
                    phoneNo = temp.address.phoneNo,
                    street = temp.address.street,
                    city = temp.address.city,
                    country = temp.address.country,
                    postalCode = temp.address.postalCode,
                },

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
                shippedAt = temp.shippedAt,
                deliveredAt = temp.deliveredAt,

                address = new AddressResponse
                {
                    id = temp.address.id,
                    fullName = temp.address.fullName,
                    phoneNo = temp.address.phoneNo,
                    street = temp.address.street,
                    city = temp.address.city,
                    country = temp.address.country,
                    postalCode = temp.address.postalCode,
                },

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

            if (nextStatus == ShipmentStatus.Shipped)
            {
                shipment.shippedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            }
            else if (nextStatus == ShipmentStatus.Delivered)
            {
                shipment.deliveredAt = DateOnly.FromDateTime(DateTime.UtcNow);
            }
            await _dbContext.SaveChangesAsync();
            return shipment.ConvertToShipmentResponse();
        }
    }
}
