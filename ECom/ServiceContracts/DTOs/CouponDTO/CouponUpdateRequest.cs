using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.CouponDTO
{
    public class CouponUpdateRequest
    {
        public string? discountType { get; set; }
        public DateOnly? expiry { get; set; }

        [Precision(18, 2)]
        public decimal? MinOrderAmount { get; set; }

        [Precision(18, 2)]
        public decimal? discountValue { get; set; }

        [Precision(18, 2)]
        public decimal? maxDiscountAmount { get; set; }
    }
}
