using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComplaintManagement.Web.Models
{
    public class Complaint
    {
        public int ComplaintId { get; set; }

        [Required]
        [StringLength(50)]
        public string ComplaintNumber { get; set; }

        [Required]
        [StringLength(200)]
        public string CustomerName { get; set; }

        [StringLength(50)]
        public string CustomerIdDocument { get; set; }

        [StringLength(200)]
        [EmailAddress]
        public string CustomerEmail { get; set; }

        [StringLength(50)]
        public string CustomerPhone { get; set; }

        [Required]
        public int SupervisedEntityId { get; set; }
        public virtual SupervisedEntity SupervisedEntity { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; }

        [StringLength(500)]
        public string Category { get; set; }

        [Required]
        public ComplaintStatus Status { get; set; }

        public DateTime ReceivedDate { get; set; }

        public DateTime? ValidationStartDate { get; set; }
        public DateTime? ValidationCompletedDate { get; set; }
        public int? ValidationUserId { get; set; }

        [StringLength(1000)]
        public string ValidationNotes { get; set; }

        public DateTime? LegalAnalysisStartDate { get; set; }
        public DateTime? LegalAnalysisCompletedDate { get; set; }
        public int? LegalAnalystUserId { get; set; }

        [StringLength(2000)]
        public string LegalAnalysisNotes { get; set; }

        public DateTime? ManagerReviewDate { get; set; }
        public int? ManagerUserId { get; set; }
        public bool? ManagerApproved { get; set; }

        [StringLength(1000)]
        public string ManagerNotes { get; set; }

        public DateTime? AdministrativeReviewStartDate { get; set; }
        public DateTime? AdministrativeCompletedDate { get; set; }
        public int? AdministrativeUserId { get; set; }

        [StringLength(2000)]
        public string ResponseToCustomer { get; set; }

        public DateTime? ResponseSentDate { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        [StringLength(500)]
        public string ExternalReferenceId { get; set; }

        public virtual ICollection<ComplaintHistory> History { get; set; }
    }
}
