using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Domain.Entities
{
    public class Register
    {
        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        [RegularExpression(@"^[\p{L}\s'-]+$", ErrorMessage = "First name cannot contain numbers or special characters.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        [RegularExpression(@"^[\p{L}\s'-]+$", ErrorMessage = "Last name cannot contain numbers or special characters.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Username is required")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = null!;

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "Phone number must start with 09 and be exactly 11 digits")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = null!;
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the Terms, Privacy Policy, and Fees.")]
        public bool AcceptTerms { get; set; }
    }
}