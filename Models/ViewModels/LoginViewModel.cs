using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public required string Email { get; set; } = null!;
        [Required]
        [DataType(DataType.Password)]
        public required string Password { get; set; } = null!;
    }
}
