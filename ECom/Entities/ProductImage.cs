using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class ProductImage
    {
        [Key]
        public Guid id { get; set; }
        public Guid productID { get; set; }

        [StringLength(1000)]
        public string imageUrl { get; set; } = string.Empty;
        public string publicID { get; set; } = string.Empty;
        public bool isPrimary { get; set; }

        [ForeignKey("productID")]
        public Product product { get; set; } = null!;
    }
}
