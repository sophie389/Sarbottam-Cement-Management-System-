using System.ComponentModel.DataAnnotations;

namespace Sarbottam_Cement_Managment_System.Models
{
    public class Visitor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Purpose { get; set; } = string.Empty;

        public DateTime EntryTime { get; set; } = new DateTime(2025, 11, 27, 10, 0, 0);

        public DateTime? ExitTime { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Exited

        public string? MeetingWith { get; set; } // Employee Name or Department
    }
}
