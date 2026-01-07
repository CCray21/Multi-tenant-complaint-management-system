using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MvcMovie.Models
{
    public class Complaint
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Tenant { get; set; } = null!;
        [Required]
        public string FullName { get; set; } = null!;
        [Required]
        public string Description { get; set; } = null!;
        [Required]
        public string Email { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        [Required]
        public string Category { get; set; } = null!;
        [Required]
        public string Company { get; set; } = null!;
        [Required]
        public DateOnly DateOfIssue { get; set; }
        [Required]
        public string PreferredContactMethod { get; set; } = null!;
        public byte[]? Evidence { get; set; }
        public string? ImageContentType { get; set; }
        public int CreatedByUserId { get; set; }
        [ForeignKey(nameof(CreatedByUserId))]
        public User CreatedByUser { get; set; } = null!;
        public int CreatedForUserId { get; set; }
        [ForeignKey(nameof(CreatedForUserId))]
        public User CreatedForUser { get; set; } = null!;
        public int? AssignedToUserId { get; set; }
        [ForeignKey(nameof(AssignedToUserId))]
        public User? AssignedToUser { get; set; }
        public ComplaintStatus Status { get; set; } = ComplaintStatus.Submitted;
        public DateTime? EscalatedAt { get; set; }
        public string? ResolutionNotes { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public bool ConsumerConfirmed { get; set; }
        public DateTime? ConfirmedAt { get; set; }
    }
}