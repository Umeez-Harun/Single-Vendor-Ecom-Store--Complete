using System;
using System.Collections.Generic;
using System.Text;

namespace Entities
{
    public class BaseEntity
    {
        public DateTime createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
        public DateTime? deletedAt { get; set; }
        public Guid? createdBy { get; set; }
        public Guid? updatedBy { get; set; }
        public Guid? deletedBy { get; set; }
        public bool isDeleted { get; set; }
    }
}
