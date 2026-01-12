using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComplaintManagement.Web.Models
{
    public class Team
    {
        public int TeamId { get; set; }

        [Required]
        [StringLength(100)]
        public string TeamName { get; set; }

        [Required]
        public TeamType TeamType { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<User> Members { get; set; }
    }
}
