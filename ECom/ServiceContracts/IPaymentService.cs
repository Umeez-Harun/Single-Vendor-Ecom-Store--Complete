using ServiceContracts.DTOs.OrderDTO;
using ServiceContracts.DTOs.PaymentDTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IPaymentService
    {
        Task<PaymentResponse> InitializePayment(Guid orderID);
        Task<PaymentResponse?> GetPaymentByID(Guid paymentID);
        Task<List<PaymentResponse>> GetPaymentsByOrderID(Guid orderID);
        Task<List<PaymentResponse>> GetPayments(int page);
        Task<List<PaymentResponse>> GetRefundRequests(int page, RefundStatus? status);
        Task<PaymentResponse> AuthorizeRefund(Guid paymentID, string userID);
    }
}
