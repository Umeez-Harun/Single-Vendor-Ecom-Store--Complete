using Entities;
using ServiceContracts.DTOs.PaymentDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IPaystackService
    {
        Task<PaystackInitializeResponse> InitiatePayment(int items, Guid paymentID);
        Task<PaystackVerifyResponse> GetPaymentFromPayStack(string paymentID);
        Task<PaymentResponse> ValidateWebhook(PaystackWebhookRequest request);
        Task<PaymentResponse> RefundWebhook(PaystackRefundRequest request);
        Task<PaymentResponse> VerifyPayment(PaystackVerifyResponse request);
        bool VerifyPayStackSignature(string requestBody, string signature);
    }
}
