using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.PaymentDTO
{
    public class PaystackRefundRequest
    {
        public string @event { get; set; } = null!;
        public PaystackRefundData data { get; set; } = null!;
    }
    public class PaystackRefundData
    {
        public string status { get; set; } = null!;
        public string transaction_reference { get; set; } = null!;
        public string refund_reference { get; set; } = null!;
        public string amount { get; set; } = null!;
        public string currency { get; set; } = null!;
        public string processor { get; set; } = null!;
        public PaystackRefundCustomer customer { get; set; } = null!;
        public int integration { get; set; }
        public string domain { get; set; } = null!;
    }

    public class PaystackRefundCustomer
    {
        public string first_name { get; set; } = null!;
        public string last_name { get; set; } = null!;
        public string email { get; set; } = null!;
    }
}
