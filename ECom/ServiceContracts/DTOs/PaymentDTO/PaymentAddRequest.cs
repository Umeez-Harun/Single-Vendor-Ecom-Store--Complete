using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.PaymentDTO
{
    public class PaymentAddRequest
    {
        public Guid orderID { get; set; }

        [Precision(18, 2)]
        public decimal amount { get; set; }

        [StringLength(50)]
        public string paymentMethod { get; set; } = string.Empty;

        [StringLength(50)]
        public string status { get; set; } = string.Empty;
        public DateTime date { get; set; }
    }
}
