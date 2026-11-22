using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class Product: BaseEntity
    {
        [Key]
        public Guid id { get; set; }

        [StringLength(100)]
        public string name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string description { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal unitPrice { get; set; }

        [Precision(18, 2)]
        public decimal wholeSalePrice { get; set; }

        [Precision(18, 2)]
        public decimal? salePrice { get; set; }

        [Precision(18, 2)]
        public DateOnly? offerStart { get; set; }

        [Precision(18, 2)]
        public DateOnly? offerEnd { get; set; }
        public Guid categoryID { get; set; }

        [ForeignKey("categoryID")]
        public Category? category { get; set; }
        public List<ProductVariant> variants { get; set; } = new List<ProductVariant>();
        public List<Review> reviews { get; set; } = new List<Review>();
        public List<ProductImage> images { get; set; } = new List<ProductImage>();
    }
}
