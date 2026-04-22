using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace EFHospitalSystem.Entities
{
    public class ApplicationUser : IdentityUser
    {

        // IdentityUser already contains:
        // Id, UserName, Email, EmailConfirmed, PasswordHash, PhoneNumber, etc.

        // Add validation for UserName
        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
        public override string UserName { get; set; }

        // Add validation for Email
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public override string Email { get; set; }

        // Custom properties
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "National ID is required")]
        [StringLength(14, MinimumLength = 14)]
        [RegularExpression(@"^\d+$", ErrorMessage = "National ID must contain only numbers")]
        public string NationalId { get; set; }

        [Required(ErrorMessage = "Date of birth is required")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        public string ProfileImage { get; set; }

        // Account tracking
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public DateTime? LastLoginDate { get; set; }

        // Navigation properties
        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patient { get; set; }
    }
}
