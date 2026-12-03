using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.StoreSettingsDTO
{
    public class ShippingChargesUpdateRequest
    {
        [Precision(18, 2)]
        public decimal? shippingWithinCity { get; set; }

        [Precision(18, 2)]
        public decimal? shippingWithinCountry { get; set; }


        [Precision(18, 2)]
        public decimal? shippingOutsideCountry { get; set; }
    }
}
