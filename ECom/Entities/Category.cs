using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entities
{
    public class Category: BaseEntity
    {
        [Key]
        public Guid id { get; set; }

        [StringLength(100)]
        public string name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string description { get; set; } = string.Empty;
        public List<Product> products { get; set; } = new List<Product>();
    }
}
