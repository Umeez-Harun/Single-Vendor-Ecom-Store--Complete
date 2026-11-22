using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.CouponDTO
{
    public class CouponAddRequest
    {
        [Required]
        public DiscountType discountType { get; set; }

        [Required]
        public DateOnly expiry { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public decimal MinOrderAmount { get; set; }

        [Required]
        [Precision(18,2)]
        [Range(0, int.MaxValue)]
        public decimal discountValue { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public decimal maxDiscountAmount { get; set; }

        public Coupon ConvertToCoupon()
        {
            return new Coupon
            {
                discountType = discountType.ToString(),
                expiry = expiry,
                MinOrderAmount = MinOrderAmount,
                discountValue = discountValue,
                maxDiscountAmount = maxDiscountAmount
            };
        }
    }
}
