using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class ProductVariant: BaseEntity
    {
        [Key]
        public Guid id { get; set; }
        public Guid productID { get; set; }

        [StringLength(50)]
        public string size { get; set; } = string.Empty;

        [StringLength(50)]
        public string color { get; set; } = string.Empty;
        public int stock {  get; set; }

        [Timestamp]
        public byte[] rowVersion { get; set; } = Array.Empty<byte>();

        [ForeignKey("productID")]
        public Product product { get; set; } = null!;
    }
}
