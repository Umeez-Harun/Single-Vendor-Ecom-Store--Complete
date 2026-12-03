using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.PaymentDTO
{
    public class PaystackVerifyResponse
    {
        public bool status { get; set; }
        public string message { get; set; } = string.Empty;
        public PaystackVerifyData data { get; set; } = new();
    }
    public class PaystackVerifyData
    {
        public long id { get; set; }
        public string status { get; set; } = string.Empty;
        public string reference { get; set; } = string.Empty;
        public long amount { get; set; }
        public string currency { get; set; } = string.Empty;
        public string gateway_response { get; set; } = string.Empty;
        public string? receipt_number { get; set; }
        public DateTime? paid_at { get; set; }
        public string channel { get; set; } = string.Empty;
        public PaystackVerifyCustomer? customer { get; set; }
    }
    public class PaystackVerifyCustomer
    {
        public string email { get; set; } = string.Empty;
    }
}
