using System.ComponentModel.DataAnnotations;

namespace JobFinder.Entities.Admininstation.DTOs.Request
{
    public class RegisterViewModel
    {
        #region Properties
        public int RoleId { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public required string Email { get; set; } 

        [Required(ErrorMessage = "Password is required")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = default!;
        public bool IsAgree { get; set; }
        #endregion
    }
}
