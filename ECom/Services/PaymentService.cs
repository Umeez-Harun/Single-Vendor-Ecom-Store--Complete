using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.OrderDTO;
using ServiceContracts.DTOs.PaymentDTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class PaymentService: IPaymentService
    {
        private readonly ApplicationDbContext _dbContext;

        public PaymentService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PaymentResponse> InitializePayment(Guid orderID)
        {
            Order? order = await _dbContext.Order.Include(temp => temp.shipment).FirstOrDefaultAsync(temp => temp.id == orderID);
            if (order == null)
            {
                throw new InvalidOperationException("Error! Order Could Not be Found");
            }
            if (!string.Equals(order.status, OrderStatus.Pending.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Error! Failed to initiate Payment");
            }

            bool hasActivePayment = await _dbContext.Payment.AnyAsync(temp => temp.orderID == orderID && (temp.status == PaymentStatus.Pending.ToString()|| temp.status == PaymentStatus.Processing.ToString()|| temp.status == PaymentStatus.Paid.ToString()));
            if (hasActivePayment)
            {
                throw new InvalidOperationException("Error! Payment Already initialized");
            }

            Payment payment = new Payment();
            payment.orderID = order.id;
            payment.amount = order.totalAmount + (order.shipment?.cost ?? 0);
            payment.status = PaymentStatus.Pending.ToString();

            await _dbContext.Payment.AddAsync(payment);
            await _dbContext.SaveChangesAsync();

            return payment.ConvertToPaymentResponse();
        }//concurrency control needed here, critical
        public async Task<PaymentResponse?> GetPaymentByID(Guid paymentID)
        {
            return await _dbContext.Payment
                .AsNoTracking()
                .Where(temp => temp.id == paymentID)
                .Select(temp => new PaymentResponse
            {
                id = temp.id,
                orderID = temp.orderID,
                amount = temp.amount,
                status = temp.status,
                date = temp.date,
                transaction = temp.transaction,
                paymentMethod = temp.paymentMethod,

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
                }).FirstOrDefaultAsync();
        }
        public async Task<List<PaymentResponse>> GetPaymentsByOrderID(Guid orderID)
        {
            return await _dbContext.Payment.AsNoTracking().Where(temp => temp.orderID == orderID)
                .OrderByDescending(temp => temp.date).ThenByDescending(temp => temp.createdAt).ThenByDescending(temp => temp.id).Select(temp => temp.ConvertToPaymentResponse()).ToListAsync();
        }
        public async Task<List<PaymentResponse>> GetPayments(int page)
        {
            int pageSize = 5;
            page = Math.Max(1, page);

            return await _dbContext.Payment.AsNoTracking().OrderByDescending(temp => temp.date).ThenByDescending(temp => temp.createdAt).ThenByDescending(temp => temp.id)
            .Skip((page - 1) * pageSize).Take(pageSize).Select(temp => temp.ConvertToPaymentResponse()).ToListAsync();
        }

        public Task<List<PaymentResponse>> GetRefundRequests(int page, RefundStatus? status)
        {
            throw new NotImplementedException();
        }

        public Task<PaymentResponse> AuthorizeRefund(Guid paymentID, string userID)
        {
            throw new NotImplementedException();
        }
    }
}
