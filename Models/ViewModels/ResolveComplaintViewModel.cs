namespace MvcMovie.Models.ViewModels
{
    public class ResolveComplaintViewModel
    {
        public int Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        public string ResolutionNotes { get; set; } = null!;
    }
}