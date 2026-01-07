using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models.ViewModels
{
    public class PhoneComplaintViewModel
    {
        [Required]
        public string CustomerEmail { get; set; } = null!;
        public string? CustomerFullName { get; set; }
        public string? CustomerPhoneNumber { get; set; }
        [Required]
        public string Company { get; set; } = null!;
        [Required]
        public string Category { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        public DateOnly DateOfIssue { get; set; }
        [Required]
        public string PreferredContactMethod { get; set; } = null!;
    }

}
