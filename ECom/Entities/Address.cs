using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class Address : BaseEntity
    {
        [Key]
        public Guid id {  get; set; }
        public Guid? userID { get; set; }

        [StringLength(100)]
        public string fullName { get; set; } = string.Empty;

        [StringLength(50)]
        public string phoneNo { get; set; } = string.Empty;

        [StringLength(50)]
        public string street { get; set; } = string.Empty;

        [StringLength(50)]
        public string city { get; set; } = string.Empty;

        [StringLength(50)]
        public string? postalCode { get; set; } = string.Empty;

        [StringLength(50)]
        public string country { get; set; } = string.Empty;

        [ForeignKey("userID")]
        public ApplicationUser? user { get; set; }
        public List<Shipment> shipments { get; set;  } = new List<Shipment>();
    }
}
