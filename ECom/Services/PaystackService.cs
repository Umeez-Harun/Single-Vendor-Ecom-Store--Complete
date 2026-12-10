using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ServiceContracts;
using ServiceContracts.DTOs.PaymentDTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;

namespace Services
{
    public class PaystackService : IPaystackService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        public PaystackService(ApplicationDbContext dbContext, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _dbContext = dbContext;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }
        public async Task<PaystackRequest> PreparePaymentData(int items, Guid paymentID)
        {
            Payment? payment = await _dbContext.Payment
                .Include(temp => temp.order)
                .ThenInclude(temp => temp.user)
                .FirstOrDefaultAsync(temp => temp.id == paymentID);
            if (payment == null)
            {
                throw new InvalidOperationException("Error! Failed To initiate Payment");
            }

            string? email = payment.order.user?.Email ?? payment.order.guestEmail;
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new InvalidOperationException("Error! Customer Email Required");
            }

            string? subAccount = _configuration["PayStack:SubAccount"];
            if (string.IsNullOrWhiteSpace(subAccount))
            {
                throw new InvalidOperationException("Error! Paystack sub-account is not configured");
            }

            int amountInCents = checked((int)decimal.Round(payment.amount * 100, 0));
            int charge = payment.amount > 1000 ? Math.Min(items * 10000, amountInCents) : 0;

            PaystackRequest request = new PaystackRequest();
            request.email = email.Trim();
            request.amount = amountInCents;
            request.currency = "KES";
            request.channels = new List<string> { "card", "mobile_money" };
            request.reference = payment.id.ToString();
            request.subaccount = subAccount;
            request.transaction_charge = charge;
            request.bearer = "account";

            return request;
        }
        public async Task<PaystackInitializeResponse> InitiatePayment(int items, Guid paymentID)
        {
            string? secretKey = _configuration["PayStack:SecretKey"];
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException("Error! Paystack secret key is not configured");
            }

            PaystackRequest request = await PreparePaymentData(items, paymentID);

            HttpClient client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://api.paystack.co/");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secretKey);

            using HttpResponseMessage responseMessage = await client.PostAsJsonAsync("transaction/initialize", request);
            if (!responseMessage.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Paystack Payment Initialization Failed ({(int)responseMessage.StatusCode})");
            }

            PaystackInitializeResponse? result = await responseMessage.Content.ReadFromJsonAsync<PaystackInitializeResponse>();
            if (result == null || !result.status)
            {
                throw new InvalidOperationException("Paystack Payment Initialization Failed");
            }
            return result;
        }
        public async Task<PaystackVerifyResponse> GetPaymentFromPayStack(string reference)
        {
            string? secretKey = _configuration["PayStack:SecretKey"];
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException("Error! Paystack secret key is not configured");
            }
            if (string.IsNullOrWhiteSpace(reference))
            {
                throw new ArgumentException("Error! Payment reference is required");
            }

            HttpClient client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://api.paystack.co/");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secretKey);

            using HttpResponseMessage responseMessage = await client.GetAsync($"transaction/verify/{Uri.EscapeDataString(reference.Trim())}");
            if (!responseMessage.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Paystack Payment Verification Failed ({(int)responseMessage.StatusCode})");
            }

            PaystackVerifyResponse? result = await responseMessage.Content.ReadFromJsonAsync<PaystackVerifyResponse>();
            if (result == null)
            {
                throw new InvalidOperationException("Paystack Payment Verification Failed");
            }
            return result;
        }
        public async Task<PaymentResponse> ValidateWebhook(PaystackWebhookRequest request)
        {
            if (request.@event != "charge.success")
            {
                throw new InvalidOperationException("Invalid Paystack Event");
            }
            if (!string.Equals(request.data.status, "success", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Error! Failed to verify Payment");
            }
            if (!string.Equals(request.data.currency, "KES", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Error! Invalid Payment Currency");
            }
            Guid paymentID = Guid.Parse(request.data.reference);
            Payment? payment = await _dbContext.Payment.Include(temp => temp.order).ThenInclude(temp => temp.shipment).FirstOrDefaultAsync(temp => temp.id == paymentID);
            if (payment == null)
            {
                throw new InvalidOperationException("Error! Failed To Verify Payment");
            }
            if (payment.amount * 100 != request.data.amount)
            {
                throw new InvalidOperationException("Error! Payment Invalid");
            }
            if(payment.status == PaymentStatus.Paid.ToString())
            {
                return payment.ConvertToPaymentResponse();
            }
            payment.status = PaymentStatus.Paid.ToString();
            payment.order.status = OrderStatus.Processing.ToString();
            if(payment.order.shipment != null)
            {
                payment.order.shipment.status = ShipmentStatus.Processing.ToString();
            }
            payment.date = request.data.paid_at;
            payment.paymentMethod = request.data.channel;
            payment.transaction = request.data.receipt_number ?? request.data.id.ToString();

            await _dbContext.SaveChangesAsync();
            return payment.ConvertToPaymentResponse();
        }
        public async Task<PaymentResponse> RefundWebhook(PaystackRefundRequest request)
        {
            throw new NotImplementedException();
        }
        public async Task<PaymentResponse> VerifyPayment(PaystackVerifyResponse request)
        {
            if (!request.status || request.data == null)
            {
                throw new InvalidOperationException("Paystack Verification Failed");
            }
            if (!string.Equals(request.data.currency, "KES", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Error! Invalid Payment Currency");
            }
            Guid paymentID = Guid.Parse(request.data.reference);
            Payment? payment = await _dbContext.Payment.Include(temp => temp.order).ThenInclude(temp => temp.shipment).FirstOrDefaultAsync(temp => temp.id == paymentID);
            if (payment == null)
            {
                throw new InvalidOperationException("Error! Failed To Verify Payment");
            }
            if (payment.status == PaymentStatus.Paid.ToString())
            {
                return payment.ConvertToPaymentResponse();
            }
            if (payment.amount * 100 != request.data.amount)
            {
                throw new InvalidOperationException("Error! Payment Invalid");
            }
            if(string.Equals(request.data.status, PaymentStatus.Failed.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                payment.status = PaymentStatus.Failed.ToString();               
            }
            if(string.Equals(request.data.status, "success", StringComparison.OrdinalIgnoreCase))
            {
                payment.status = PaymentStatus.Paid.ToString();
                payment.order.status = OrderStatus.Processing.ToString();
                if(payment.order.shipment  != null)
                {
                    payment.order.shipment.status = ShipmentStatus.Processing.ToString();
                }
                payment.date = request.data.paid_at ?? throw new InvalidOperationException("Critical Info missing");
                payment.paymentMethod = request.data.channel;
                payment.transaction = request.data.receipt_number ?? request.data.id.ToString();
            }

            await _dbContext.SaveChangesAsync();
            return payment.ConvertToPaymentResponse();
        }
        public bool VerifyPayStackSignature(string requestBody, string signature)
        {
            byte[] key = Encoding.UTF8.GetBytes(_configuration["PayStack:SecretKey"]!);
            byte[] body = Encoding.UTF8.GetBytes(requestBody);

            using HMACSHA512 hmac = new HMACSHA512(key);
            byte[] hash = hmac.ComputeHash(body);

            byte[] receivedSignature = Convert.FromHexString(signature);

            return CryptographicOperations.FixedTimeEquals(receivedSignature, hash);
        }
    }
}
