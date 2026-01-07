using System.ComponentModel.DataAnnotations;
namespace MvcMovie.Models.ViewModels

{
    public class AssignComplaintViewModel
    {
        public int ComplaintId { get; set; }
        [Required]
        public int SupportUserId { get; set; }
    }
}
