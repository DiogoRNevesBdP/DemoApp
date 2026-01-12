using ComplaintManagement.Web.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComplaintManagement.Web.ViewModels
{
    public class ComplaintListViewModel
    {
        public int ComplaintId { get; set; }
        public string ComplaintNumber { get; set; }
        public string CustomerName { get; set; }
        public string SupervisedEntityName { get; set; }
        public string Category { get; set; }
        public ComplaintStatus Status { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string AssignedToUser { get; set; }
    }

    public class ComplaintDetailsViewModel
    {
        public int ComplaintId { get; set; }
        public string ComplaintNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerIdDocument { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string SupervisedEntityName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public ComplaintStatus Status { get; set; }
        public DateTime ReceivedDate { get; set; }

        // Validation
        public DateTime? ValidationStartDate { get; set; }
        public DateTime? ValidationCompletedDate { get; set; }
        public string ValidationUserName { get; set; }
        public string ValidationNotes { get; set; }

        // Legal Analysis
        public DateTime? LegalAnalysisStartDate { get; set; }
        public DateTime? LegalAnalysisCompletedDate { get; set; }
        public string LegalAnalystUserName { get; set; }
        public string LegalAnalysisNotes { get; set; }

        // Manager Review
        public DateTime? ManagerReviewDate { get; set; }
        public string ManagerUserName { get; set; }
        public bool? ManagerApproved { get; set; }
        public string ManagerNotes { get; set; }

        // Administrative
        public DateTime? AdministrativeReviewStartDate { get; set; }
        public DateTime? AdministrativeCompletedDate { get; set; }
        public string AdministrativeUserName { get; set; }
        public string ResponseToCustomer { get; set; }
        public DateTime? ResponseSentDate { get; set; }

        public List<ComplaintHistoryViewModel> History { get; set; }
    }

    public class ComplaintHistoryViewModel
    {
        public string UserName { get; set; }
        public string Action { get; set; }
        public string Notes { get; set; }
        public DateTime ActionDate { get; set; }
        public ComplaintStatus OldStatus { get; set; }
        public ComplaintStatus NewStatus { get; set; }
    }

    public class CompleteValidationViewModel
    {
        public int ComplaintId { get; set; }

        [Required]
        public bool Approved { get; set; }

        [Required]
        [StringLength(1000)]
        [Display(Name = "Validation Notes")]
        public string Notes { get; set; }
    }

    public class CompleteLegalAnalysisViewModel
    {
        public int ComplaintId { get; set; }

        [Required]
        [StringLength(2000)]
        [Display(Name = "Legal Analysis Notes")]
        public string Notes { get; set; }
    }

    public class ManagerReviewViewModel
    {
        public int ComplaintId { get; set; }

        [Required]
        public bool Approved { get; set; }

        [Required]
        [StringLength(1000)]
        [Display(Name = "Manager Notes")]
        public string Notes { get; set; }
    }

    public class SendResponseViewModel
    {
        public int ComplaintId { get; set; }

        [Required]
        [StringLength(2000)]
        [Display(Name = "Response to Customer")]
        public string ResponseText { get; set; }
    }
}
