using ServiceContracts.DTOs.PaymentDTO;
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
    }
}
