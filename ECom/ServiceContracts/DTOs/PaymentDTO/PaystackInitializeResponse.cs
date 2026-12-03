using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.PaymentDTO
{
    public class PaystackInitializeResponse
    {
        public bool status { get; set; }
        public string message { get; set; } = string.Empty;
        public PaystackInitializeData data { get; set; } = new();
    }
    public class PaystackInitializeData
    {
        public string authorization_url { get; set; } = string.Empty;
        public string access_code { get; set; } = string.Empty;
        public string reference { get; set; } = string.Empty;
    }
}
