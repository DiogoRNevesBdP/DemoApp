using ComplaintManagement.Web.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComplaintManagement.Web.ViewModels
{
    public class UserListViewModel
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
        public string TeamName { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateUserViewModel
    {
        [Required]
        [StringLength(100)]
        public string Username { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [StringLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [Display(Name = "Role")]
        public UserRole Role { get; set; }

        [Display(Name = "Team")]
        public int? TeamId { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class EditUserViewModel
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [StringLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Role")]
        public UserRole Role { get; set; }

        [Display(Name = "Team")]
        public int? TeamId { get; set; }

        public bool IsActive { get; set; }
    }

    public class TeamListViewModel
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; }
        public TeamType TeamType { get; set; }
        public string Description { get; set; }
        public int MemberCount { get; set; }
        public bool IsActive { get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalComplaints { get; set; }
        public int ImportedComplaints { get; set; }
        public int UnderValidation { get; set; }
        public int UnderLegalAnalysis { get; set; }
        public int AwaitingManagerApproval { get; set; }
        public int UnderAdministrativeReview { get; set; }
        public int ClosedComplaints { get; set; }
        public int TotalUsers { get; set; }
        public int TotalTeams { get; set; }
        public int TotalSupervisedEntities { get; set; }
        public List<ComplaintListViewModel> RecentComplaints { get; set; }
    }
}
