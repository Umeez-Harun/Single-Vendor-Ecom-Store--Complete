using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ServiceContracts.DTOs.PaymentDTO
{
    public class PaystackRequest
    {
        public string email { get; set; } = string.Empty;
        public long amount { get; set; }
        public string currency { get; set; } = string.Empty;
        public string reference { get; set; } = string.Empty;
        public List<string> channels { get; set; } = new List<string>();
        public string subaccount { get; set; } = string.Empty;

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public long? transaction_charge { get; set; }
        public string bearer { get; set; } = string.Empty;
    }
}
