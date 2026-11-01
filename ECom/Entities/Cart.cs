using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class Cart: TimeStamp
    {
        [Key]
        public Guid id {  get; set; }
        public Guid? userID { get; set; }
        public Guid? guestCartID { get; set; }

        [ForeignKey("userID")]
        public ApplicationUser? user { get; set; }
        public List<CartItem> cartItems { get; set; } = new List<CartItem>();
    }
}
