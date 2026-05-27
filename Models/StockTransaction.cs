using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sarbottam_Cement_Managment_System.Models
{
    public class StockTransaction
    {
        [Key]
        public int Id { get; set; }

        public int? ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        public int? RawMaterialId { get; set; }
        [ForeignKey("RawMaterialId")]
        public RawMaterial? RawMaterial { get; set; }

        [Required]
        public string TransactionType { get; set; } = "In"; // "In" or "Out"

        public int Quantity { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public string? Remarks { get; set; }
    }
}
