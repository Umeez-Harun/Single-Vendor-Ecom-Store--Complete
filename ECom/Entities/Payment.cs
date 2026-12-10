using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class Payment: TimeStamp
    {
        [Key]
        public Guid id {  get; set; }
        public Guid orderID { get; set; }

        [Precision(18, 2)]
        public decimal amount { get; set; }

        [StringLength(50)]
        public string paymentMethod { get; set; } = string.Empty;

        [StringLength(50)]
        public string status { get; set; } = string.Empty;
        public DateTime date { get; set; }

        [Timestamp]
        public byte[] rowVersion { get; set; } = Array.Empty<byte>();

        [StringLength(50)]
        public string transaction {  get; set; } = string.Empty;
        public bool isRefundRequested { get; set; }
        public bool isRefundAuthorized { get; set; }
        public Guid? authorizedBy { get; set; }

        [ForeignKey("authorizedBy")]
        public ApplicationUser? user { get; set; }

        [ForeignKey("orderID")]
        public Order order { get; set; } = null!;
    }
}
