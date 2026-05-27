using System.ComponentModel.DataAnnotations;

namespace Sarbottam_Cement_Managment_System.Models
{
    public class Complaint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        public string? ContactInfo { get; set; }

        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Open"; // Open, In Progress, Resolved, Closed

        public string? ResolutionRemarks { get; set; }
    }
}
