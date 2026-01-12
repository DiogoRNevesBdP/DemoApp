using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ComplaintManagement.Web.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string Username { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(200)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(256)]
        public string PasswordHash { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public int? TeamId { get; set; }
        public virtual Team Team { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public virtual ICollection<ComplaintHistory> ComplaintHistories { get; set; }
    }
}
