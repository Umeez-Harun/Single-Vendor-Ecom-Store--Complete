using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class Order: TimeStamp
    {
        [Key]
        public Guid id { get; set; }
        public Guid? userID { get; set; }

        [StringLength(50)]
        public string status { get; set; } = string.Empty;

        [StringLength(50)]
        public string deliveryMethod { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal subTotal { get; set; }

        [Precision(18, 2)]
        public decimal? discountAmount { get; set; }

        [Precision(18, 2)]
        public decimal totalAmount { get; set; }
        public Guid? couponID { get; set; }
        public Guid? guestID { get; set; }

        [Timestamp]
        public byte[] rowVersion { get; set; } = Array.Empty<byte>();

        [EmailAddress]
        [StringLength(256)]
        public string? guestEmail { get; set; }

        [ForeignKey("couponID")]
        public Coupon? coupon { get; set; }

        [ForeignKey("userID")]
        public ApplicationUser? user { get; set; }
        public List<OrderItem> orderItems { get; set; } = new List<OrderItem>();
        public Shipment? shipment { get; set; }
        public Payment? payment { get; set; }
    }
}
