using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Core.Application.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Field {0} cannot be empty.")]
        [DataType(DataType.Text)]
        public required string Name { get; set; }
        [Required(ErrorMessage = "Field {0} cannot be empty.")]
        [DataType(DataType.Text)]
        public required string LastName { get; set; }
        [Required(ErrorMessage = "Field {0} cannot be empty.")]
        [DataType(DataType.EmailAddress)]
        public required string Email { get; set; }
        [Required(ErrorMessage = "Field {0} cannot be empty.")]
        [DataType(DataType.Password)]
        public required string Password { get; set; }
        [Required(ErrorMessage = "Field {0} cannot be empty.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords must match.")]
        public required string ConfirmPassword { get; set; }
    }
}
