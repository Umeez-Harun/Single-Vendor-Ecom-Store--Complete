using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class Shipment: TimeStamp
    {
        [Key]
        public Guid id {  get; set; }
        public Guid orderID { get; set; }
        public Guid addressID { get; set; }

        [StringLength(100)]
        public string? carrier { get; set; } = string.Empty;

        [StringLength(100)]
        public string? trackingNo { get; set; } = string.Empty;

        [StringLength(50)]
        public string status { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal cost { get; set; }
        public DateOnly? shippedAt { get; set; }
        public DateOnly? deliveredAt { get; set; }

        [ForeignKey("orderID")]
        public Order order { get; set; } = null!;

        [ForeignKey("addressID")]
        public Address address {  get; set; } = null!;

    }
}
