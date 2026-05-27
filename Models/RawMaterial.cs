using System.ComponentModel.DataAnnotations;

namespace Sarbottam_Cement_Managment_System.Models
{
    public class RawMaterial
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? SupplierName { get; set; }

        public int AvailableQuantity { get; set; } // e.g., in Tons

        [Required]
        public string Unit { get; set; } = "Ton";
    }
}
