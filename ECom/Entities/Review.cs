using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class Review: BaseEntity
    {
        [Key]
        public Guid id {  get; set; }
        public Guid userID { get; set; }
        public Guid productID { get; set; }
        public int rating { get; set; }

        [StringLength(1000)]
        public string comment { get; set; } = string.Empty;

        [StringLength(50)]
        public string status { get; set; } = string.Empty;

        [ForeignKey("userID")]
        public ApplicationUser? user { get; set; }

        [ForeignKey("productID")]
        public Product? product { get; set; }
    }
}
