using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class CartItem
    {
        [Key]
        public Guid id {  get; set; }
        public Guid cartID { get; set; }
        public Guid productVariantID { get; set; }
        public int quantity { get; set; }

        [ForeignKey("cartID")]
        public Cart? cart { get; set; }

        [ForeignKey("productVariantID")]
        public ProductVariant variant { get; set; } = null!;
    }
}
