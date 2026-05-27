using System.ComponentModel.DataAnnotations;

namespace Sarbottam_Cement_Managment_System.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Grade { get; set; } = string.Empty; // e.g., OPC, PPC

        public string? Description { get; set; }

        public int AvailableStock { get; set; } // In bags or tons

        public decimal PricePerUnit { get; set; }
    }
}
