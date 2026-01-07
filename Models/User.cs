using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; } = null!;
        [Required]
        public string Email { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        [Required]
        public string Role { get; set; } = "Customer";
        [Required]
        public string Tenant { get; set; } = null!;
    }
}
