using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.CouponDTO
{
    public class CouponResponse
    {
        public Guid id { get; set; }
        public string code { get; set; } = string.Empty;
        public string discountType { get; set; } = string.Empty;
        public DateOnly expiry { get; set; }
        public decimal MinOrderAmount { get; set; }
        public decimal discountValue { get; set; }
        public decimal maxDiscountAmount { get; set; }
        public bool isActive { get; set; }
    }

    public static class CouponExtension
    {
        public static CouponResponse ConvertToCouponResponse(this Coupon coupon)
        {
            return new CouponResponse
            {
                id = coupon.id,
                code = coupon.code,
                discountType = coupon.discountType,
                expiry = coupon.expiry,
                MinOrderAmount = coupon.MinOrderAmount,
                discountValue = coupon.discountValue,
                maxDiscountAmount = coupon.maxDiscountAmount,
                isActive = coupon.isActive
            };
        }
    }
}
