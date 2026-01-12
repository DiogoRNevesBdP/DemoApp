using System;
using System.ComponentModel.DataAnnotations;

namespace ComplaintManagement.Web.Models
{
    public class ComplaintHistory
    {
        public int ComplaintHistoryId { get; set; }

        [Required]
        public int ComplaintId { get; set; }
        public virtual Complaint Complaint { get; set; }

        [Required]
        public int UserId { get; set; }
        public virtual User User { get; set; }

        [Required]
        public ComplaintStatus OldStatus { get; set; }

        [Required]
        public ComplaintStatus NewStatus { get; set; }

        [Required]
        [StringLength(100)]
        public string Action { get; set; }

        [StringLength(1000)]
        public string Notes { get; set; }

        [Required]
        public DateTime ActionDate { get; set; }
    }
}
