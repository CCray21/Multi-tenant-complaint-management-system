using System.ComponentModel.DataAnnotations;

namespace MvcMovie.Models.ViewModels
{
    public class CreateComplaintViewModel
    {
        [Required]
        public string Company { get; set; } = null!;
        [Required]
        public string Category { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        public DateOnly DateOfIssue { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        [Required]
        public string PreferredContactMethod { get; set; } = null!;
        public IFormFile? Evidence { get; set; }
    }
}
