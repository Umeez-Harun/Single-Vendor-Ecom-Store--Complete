using Azure.Core;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ServiceContracts;
using ServiceContracts.DTOs.AddressDTO;
using ServiceContracts.DTOs.CartDTO;
using ServiceContracts.DTOs.CouponDTO;
using ServiceContracts.DTOs.OrderDTO;
using ServiceContracts.DTOs.PaymentDTO;
using ServiceContracts.DTOs.ShippingDTO;
using ServiceContracts.Enums;
using ServiceContracts.Helper;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using static Azure.Core.HttpHeader;

namespace Services
{
    public class OrderService : IOrderService
    {
        private readonly ICartService _cartService;
        private readonly ICouponService _couponService;
        private readonly ApplicationDbContext _dbContext;
        private readonly IProductService _productService;
        private readonly IAddressService _addressService;
        private readonly IShipmentService _shipmentService;
        private readonly IPaymentService _paymentService;
        private readonly IPaystackService _payStackService;
        private readonly IVariantService _variantService;
        public OrderService(ICartService cartService, ICouponService couponService, IProductService productService, IAddressService addressService,ApplicationDbContext dbContext, IShipmentService shipmentService, IPaymentService paymentService, IPaystackService payStackService, IVariantService variantService)
        {
            _cartService = cartService;
            _couponService = couponService;
            _productService = productService;
            _dbContext = dbContext;
            _addressService = addressService;
            _shipmentService = shipmentService;
            _paymentService = paymentService;
            _payStackService = payStackService;
            _variantService = variantService;
        }

        public async Task<OrderResponse> CreateOrder(Guid? userID, Guid? guestID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            decimal? subTotal = await _cartService.ValidateCart(userID, guestID);
            if (subTotal == null || subTotal.Value <= 0)
            {
                throw new InvalidOperationException("Error! Could Not Process your order, Please try again later");
            }
            Cart? cart = await _dbContext.Cart.AsNoTracking().Include(temp => temp.cartItems).ThenInclude(temp => temp.variant).ThenInclude(temp => temp.product).
                ThenInclude(temp => temp.images.OrderByDescending(temp => temp.isPrimary).ThenBy(temp => temp.id).Take(1))
                .FirstOrDefaultAsync(temp => temp.userID == userID && temp.guestID == guestID);

            if (cart == null || cart.cartItems.Count == 0)
            {
                throw new InvalidOperationException("Error! Cart is Empty. Please Add Items to cart");
            }   
            Order order = new Order();
            order.userID = cart.userID;
            order.guestID = cart.guestID;
            order.status = OrderStatus.Pending.ToString();       
            order.subTotal = subTotal.Value;

            order.totalAmount = subTotal.Value;
            order.deliveryMethod = DeliveryMethod.NotSet.ToString();
            order.discountAmount = 0m;

            order.orderItems = cart.cartItems.Select(temp => new OrderItem
            {
                productVariantID = temp.productVariantID,
                productName = temp.variant.product.name,
                size = temp.variant.size,
                color = temp.variant.color,
                quantity = temp.quantity,
                unitPrice = _productService.GetCurrentPrice(temp.variant.product, temp.quantity)
            }).ToList();

            await _dbContext.Order.AddAsync(order);
            await _cartService.ClearCart(userID, guestID);
            await _dbContext.SaveChangesAsync();

            return order.ConvertToOrderResponse();
        }   
        public async Task<OrderResponse> PlaceOrder(Guid? userID, Guid? guestID, OrderAddRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Please fill required field correctly");
            }
            if (request.delivery == DeliveryMethod.NotSet)
            {
                throw new ArgumentException("Choose a delivery method: Pickup or Delivery");
            }
            if (userID == null && string.IsNullOrWhiteSpace(request.guestEmail))
            {
                throw new ArgumentException("Email is required for guest orders");
            }
            bool isDelivery = request.delivery == DeliveryMethod.Delivery;           
            if (isDelivery)
            {
                bool hasNewAddress = request.address != null;
                bool hasSavedAddress = request.addressID != null;

                if (hasNewAddress == hasSavedAddress)
                {
                    throw new ArgumentException("Delivery requires exactly one of address or addressID");
                }
            }
            await using IDbContextTransaction transaction = await _dbContext.Database.BeginTransactionAsync();
            OrderResponse orderResponse = await CreateOrder(userID, guestID);
            Order? order = await _dbContext.Order.Include(temp => temp.orderItems).Include(temp => temp.user).FirstOrDefaultAsync(temp => temp.id == orderResponse.id);
            if(order == null)
            {
                throw new InvalidOperationException("Order Could Not be Found");
            }
            order.deliveryMethod = request.delivery.ToString().Trim();
            decimal couponDiscount = await _couponService.ValidateCoupon(request.coupon, order.subTotal);
            order.totalAmount -= couponDiscount;
            order.guestEmail = order.user?.Email ?? request.guestEmail!.Trim().ToLowerInvariant();
            foreach (OrderItem item in order.orderItems)
            {
                await _variantService.DecreaseStock(item.productVariantID, item.quantity);
            }
            if (isDelivery)
            {
                AddressResponse? address = request.addressID != null
                    ? await _addressService.GetAddressByID(userID?.ToString(), request.addressID.Value)
                    : await _addressService.AddAddress(userID, request.address!);
                if (address == null)
                {
                    throw new InvalidOperationException("Address could not be found");
                }
                await _shipmentService.CreateShipment(order.id, address);
            }
            PaymentResponse payment = await _paymentService.InitializePayment(order.id);
            await transaction.CommitAsync();

            PaystackInitializeResponse paymentInitialize = await _payStackService.InitiatePayment(order.orderItems.Sum(temp => temp.quantity), payment.id);
            OrderResponse response = order.ConvertToOrderResponse();
            response.paymentUrl = paymentInitialize.data.authorization_url;

            return response;
        }
        public async Task<OrderResponse?> GetOrderByID(Guid orderID)
        {
            return await _dbContext.Order
                .AsNoTracking()
                .Where(temp => temp.id == orderID)
                .Select(temp => new OrderResponse
                {
                    id = temp.id,
                    userID = temp.userID,
                    guestID = temp.guestID,
                    status = temp.status,
                    subTotal = temp.subTotal,
                    discountAmount = temp.discountAmount,
                    totalAmount = temp.totalAmount,

                    payment = temp.payment == null ? null : new PaymentResponse
                    {
                        id = temp.payment.id,
                        orderID = temp.payment.orderID,
                        amount = temp.payment.amount,
                        paymentMethod = temp.payment.paymentMethod,
                        status = temp.payment.status,
                        date = temp.payment.date,
                        transaction = temp.payment.transaction,
                    },
               
                    items = temp.orderItems.Select(item => new OrderItemResponse
                    {
                        id = item.id,
                        orderID = item.orderID,
                        productName = item.productName,
                        productVariantID = item.productVariantID,
                        size = item.size,
                        color = item.color,
                        quantity = item.quantity,
                        unitPrice = item.unitPrice,

                        image = item.productVariant == null? null : item.productVariant.product.images
                        .Where(image => image.isPrimary)
                        .Select(image => image.imageUrl)
                        .FirstOrDefault()
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<OrderResponse?> GetMyOrderByID(Guid? userID, Guid? guestID, Guid orderID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            return await _dbContext.Order
                .AsNoTracking()
                .Where(temp => temp.id == orderID && temp.userID == userID && temp.guestID == guestID)
                .Select(temp => new OrderResponse
                {
                    id = temp.id,
                    userID = temp.userID,
                    guestID = temp.guestID,
                    status = temp.status,
                    subTotal = temp.subTotal,
                    discountAmount = temp.discountAmount,
                    totalAmount = temp.totalAmount,

                    payment = temp.payment == null ? null : new PaymentResponse
                    {
                        id = temp.payment.id,
                        orderID = temp.payment.orderID,
                        amount = temp.payment.amount,
                        paymentMethod = temp.payment.paymentMethod,
                        status = temp.payment.status,
                        date = temp.payment.date,
                        transaction = temp.payment.transaction,
                    },

                    items = temp.orderItems.Select(item => new OrderItemResponse
                    {
                        id = item.id,
                        orderID = item.orderID,
                        productName = item.productName,
                        productVariantID = item.productVariantID,
                        size = item.size,
                        color = item.color,
                        quantity = item.quantity,
                        unitPrice = item.unitPrice,

                        image = item.productVariant == null ? null : item.productVariant.product.images
                        .Where(image => image.isPrimary)
                        .Select(image => image.imageUrl)
                        .FirstOrDefault()
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<List<OrderResponse>> GetMyOrders(Guid? userID, Guid? guestID, int page, OrderStatus? status)
        {
            page = Math.Max(1, page);
            int pageSize = 5;
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            return await _dbContext.Order
                .AsNoTracking()
                .Where(temp => temp.userID == userID && temp.guestID == guestID && (status == null || temp.status == status.ToString()))
                .OrderByDescending(temp => temp.createdAt)
                .ThenByDescending(temp => temp.id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(temp => new OrderResponse
                {
                    id = temp.id,
                    userID = temp.userID,
                    guestID = temp.guestID,
                    status = temp.status,
                    subTotal = temp.subTotal,
                    discountAmount = temp.discountAmount,
                    totalAmount = temp.totalAmount,

                    items = temp.orderItems.Select(item => new OrderItemResponse
                    {
                        id = item.id,
                        orderID = item.orderID,
                        productName = item.productName,
                        productVariantID = item.productVariantID,
                        size = item.size,
                        color = item.color,
                        quantity = item.quantity,
                        unitPrice = item.unitPrice,

                        image = item.productVariant == null ? null : item.productVariant.product.images
                        .Where(image => image.isPrimary)
                        .Select(image => image.imageUrl)
                        .FirstOrDefault()
                    }).ToList()
                })
                .ToListAsync();
        }
        public async Task<List<OrderResponse>> GetAllOrders(int page, OrderStatus? status)
        {
            page = Math.Max(1, page);
            int pageSize = 10;

            return await _dbContext.Order
                .AsNoTracking()
                .Where(temp => status == null || temp.status == status.ToString())
                .OrderByDescending(temp => temp.createdAt)
                .ThenByDescending(temp => temp.id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(temp => new OrderResponse
                {
                    id = temp.id,
                    userID = temp.userID,
                    guestID = temp.guestID,
                    status = temp.status,
                    subTotal = temp.subTotal,
                    discountAmount = temp.discountAmount,
                    totalAmount = temp.totalAmount,

                    items = temp.orderItems.Select(item => new OrderItemResponse
                    {
                        id = item.id,
                        orderID = item.orderID,
                        productName = item.productName,
                        productVariantID = item.productVariantID,
                        size = item.size,
                        color = item.color,
                        quantity = item.quantity,
                        unitPrice = item.unitPrice,

                        image = item.productVariant == null ? null : item.productVariant.product.images
                        .Where(image => image.isPrimary)
                        .Select(image => image.imageUrl)
                        .FirstOrDefault()
                    }).ToList()
                })
                .ToListAsync();
        }
        public async Task<OrderResponse> CancelOrder(Guid? userID, Guid? guestID, Guid orderID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            Order? order = await _dbContext.Order.Include(temp => temp.orderItems).Include(temp => temp.payment).Include(temp => temp.shipment).FirstOrDefaultAsync(temp => temp.id == orderID && temp.userID == userID && temp.guestID == guestID);
            if(order == null)
            {
                throw new InvalidOperationException("Error! Order Not Found");
            }
            if(!string.Equals(order.status, OrderStatus.Processing.ToString(), StringComparison.OrdinalIgnoreCase) && !string.Equals(order.status, OrderStatus.Pending.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Error! Order Cannot Be Cancelled");
            }

            if(string.Equals(order.status, OrderStatus.Processing.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                //refund user, mate
            }
            foreach(OrderItem item in order.orderItems)
            {
                await _variantService.IncreaseStock(item.productVariantID, item.quantity);
            }
            if(order.shipment != null)
            {
                order.shipment.status = ShipmentStatus.Cancelled.ToString();
                order.shipment.updatedAt = DateTime.UtcNow;
            }       
            order.status = OrderStatus.Cancelled.ToString();
            order.updatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return order.ConvertToOrderResponse();
        }
        public async Task<OrderResponse> UpdateOrderStatus(Guid orderID)
        {
            Order? order = await _dbContext.Order.Include(temp => temp.orderItems).Include(temp => temp.shipment).Include(temp => temp.payment).FirstOrDefaultAsync(temp => temp.id == orderID);
            if (order == null)
            {
                throw new InvalidOperationException("Error! Order Not Found");
            }
            Dictionary<OrderStatus, OrderStatus> allowedTransitions = new()
            {
                { OrderStatus.Processing, OrderStatus.Shipped },
                { OrderStatus.Shipped, OrderStatus.Delivered }
            };
            if (!Enum.TryParse(order.status, true, out OrderStatus currentStatus) || !allowedTransitions.TryGetValue(currentStatus, out OrderStatus nextStatus))
            {
                throw new InvalidOperationException("Error! Order Status Cannot Be Updated");
            }
            order.status = nextStatus.ToString();

            IDbContextTransaction transaction = await _dbContext.Database.BeginTransactionAsync();
            order.updatedAt = DateTime.UtcNow;
            if(order.shipment != null)
            {
                await _shipmentService.UpdateShipmentStatus(order.shipment.id);
            }
            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            return order.ConvertToOrderResponse();
        }
        public async Task<OrderResponse> MarkOrderAsFailed(Guid orderID)
        {
            Order? order = await _dbContext.Order.Include(temp => temp.orderItems).Include(temp => temp.payment).Include(temp => temp.shipment).FirstOrDefaultAsync(temp => temp.id == orderID);
            if (order == null)
            {
                throw new InvalidOperationException("Error! Order Not Found");
            }
            if(!string.Equals(order.status, OrderStatus.Processing.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Error! Unable to process this request.");
            }
            foreach(OrderItem item in order.orderItems)
            {
                await _variantService.IncreaseStock(item.productVariantID, item.quantity);
            }
            //refund orders
            if(order.shipment != null)
            {
                order.shipment.status = ShipmentStatus.Failed.ToString();
                order.shipment.updatedAt = DateTime.UtcNow;
            }
            order.status = OrderStatus.Failed.ToString();
            order.updatedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return order.ConvertToOrderResponse();
        }
        public async Task<List<OrderResponse>> GetOrderByEmail(string email, int page)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Please provide an email to search for an order");
            }
            page = Math.Max(1, page);
            int pageSize = 5;
            email = email.Trim();

            return await _dbContext.Order
                .AsNoTracking()
                .Where(temp => temp.guestEmail == email)
                .OrderByDescending(temp => temp.createdAt)
                .ThenByDescending(temp => temp.id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(temp => new OrderResponse
                {
                    id = temp.id,
                    userID = temp.userID,
                    guestID = temp.guestID,
                    status = temp.status,
                    subTotal = temp.subTotal,
                    discountAmount = temp.discountAmount,
                    totalAmount = temp.totalAmount,

                    payment = temp.payment == null ? null : new PaymentResponse
                    {
                        id = temp.payment.id,
                        orderID = temp.payment.orderID,
                        amount = temp.payment.amount,
                        paymentMethod = temp.payment.paymentMethod,
                        status = temp.payment.status,
                        date = temp.payment.date,
                        transaction = temp.payment.transaction,
                    },

                    items = temp.orderItems.Select(item => new OrderItemResponse
                    {
                        id = item.id,
                        orderID = item.orderID,
                        productName = item.productName,
                        productVariantID = item.productVariantID,
                        size = item.size,
                        color = item.color,
                        quantity = item.quantity,
                        unitPrice = item.unitPrice,

                        image = item.productVariant == null ? null : item.productVariant.product.images
                        .Where(image => image.isPrimary)
                        .Select(image => image.imageUrl)
                        .FirstOrDefault()
                    }).ToList()
                })
                .ToListAsync();
        }
    }
}
