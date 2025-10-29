using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Domain.Entities
{
    public class Profile
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "First Name")]
        [RegularExpression(@"^[\p{L}\s'-]+$", ErrorMessage = "First name can only contain letters, spaces, hyphens, or apostrophes.")]
        public string FirstName { get; set; } = null!;

        [Required]
        [Display(Name = "Last Name")]
        [RegularExpression(@"^[\p{L}\s'-]+$", ErrorMessage = "Last name can only contain letters, spaces, hyphens, or apostrophes.")]
        public string LastName { get; set; } = null!;

        [Required]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }


        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "Phone number must start with 09 and be exactly 11 digits")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = null!;

        [DataType(DataType.Password)]
        [Display(Name = "Old Password")]
        public string? OldPassword { get; set; }

        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [Display(Name = "New Password")]
        public string? NewPassword { get; set; }
        public string? ProfilePicturePath { get; set; }
    }
}