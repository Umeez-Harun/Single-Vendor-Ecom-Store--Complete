using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.CouponDTO
{
    public class CouponSearchRequest
    {
        public string? search { get; set; }
        public bool isActive { get; set; }
        public bool isExpired { get; set; }

    }
}
