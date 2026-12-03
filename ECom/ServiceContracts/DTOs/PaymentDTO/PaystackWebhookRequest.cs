using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.PaymentDTO
{
    public class PaystackWebhookRequest
    {
        public string @event { get; set; } = string.Empty;
        public PaystackWebhookData data { get; set; } = new();
    }
    public class PaystackWebhookData
    {
        public long id { get; set; }
        public string status { get; set; } = string.Empty;
        public string reference { get; set; } = string.Empty;
        public long amount { get; set; }
        public string currency { get; set; } = string.Empty;
        public string gateway_response { get; set; } = string.Empty;
        public DateTime paid_at { get; set; }
        public string channel { get; set; } = string.Empty;
        public long? fees { get; set; }
        public string? receipt_number { get; set; }
        public PaystackWebhookCustomer? customer { get; set; }
    }
    public class PaystackWebhookCustomer
    {
        public string email { get; set; } = string.Empty;
    }
}
