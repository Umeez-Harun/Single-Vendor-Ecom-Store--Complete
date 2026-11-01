using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public class Coupon: BaseEntity
    {
        [Key]
        public Guid id {  get; set; }

        [StringLength(50)]
        public string code { get; set; } = string.Empty;

        [StringLength(50)]
        public string discountType { get; set; } = string.Empty;
        public DateOnly expiry { get; set; }

        [Precision(18,2)]
        public decimal MinOrderAmount { get; set; }

        [Precision(18, 2)]
        public decimal discountValue { get; set; }

        [Precision(18, 2)]
        public decimal maxDiscountAmount { get; set; }
        public bool isActive { get; set; }
    }
}
