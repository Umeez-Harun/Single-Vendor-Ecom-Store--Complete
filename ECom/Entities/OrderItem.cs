using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class OrderItem
    {
        [Key]
        public Guid id { get; set; }
        public Guid orderID { get; set; }
        public Guid productVariantID { get; set; }
        public string productName { get; set; } = string.Empty;
        public string size { get; set; } = string.Empty;
        public string color { get; set; } = string.Empty;
        public int quantity { get; set; }

        [Precision(18, 2)]
        public decimal unitPrice { get; set; }

        [ForeignKey("orderID")]
        public Order? order { get; set; }

        [ForeignKey("productVariantID")]
        public ProductVariant? productVariant { get; set; }
    }
}
