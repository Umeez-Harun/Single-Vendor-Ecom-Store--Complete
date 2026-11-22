using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class StoreSettings
    {
        [Key]
        public Guid id { get; set; }

        [StringLength(100)]
        [Required]
        public string storeName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string email { get; set; } = string.Empty;

        [Required]
        [StringLength(16)]
        public string phoneNo { get; set; } = string.Empty;


        [StringLength(50)]
        public string country { get; set; } = string.Empty;

        [StringLength(50)]
        public string city {  get; set; } = string.Empty;

        [Required]
        [Precision(18, 2)]
        public decimal shippingWithinCity { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal shippingWithinCountry { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal shippingOutsideCountry { get; set; }
        public DateTime updatedAt { get; set; }
        public Guid? updatedBy { get; set; }

        [ForeignKey("updatedBy")]
        public ApplicationUser? user { get; set; }
    }
}
