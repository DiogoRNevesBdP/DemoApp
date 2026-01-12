using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComplaintManagement.Web.Models
{
    public class SupervisedEntity
    {
        public int SupervisedEntityId { get; set; }

        [Required]
        [StringLength(200)]
        public string EntityName { get; set; }

        [StringLength(50)]
        public string EntityCode { get; set; }

        [StringLength(20)]
        public string EntityType { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<Complaint> Complaints { get; set; }
    }
}
