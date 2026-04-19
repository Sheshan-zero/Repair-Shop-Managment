using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepairShopManagement.Models;

public class Invoice
{
    public int Id { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal ServiceCharge { get; set; }
    
    [Column(TypeName = "decimal(18,2)")]
    public decimal PartsTotal { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount => ServiceCharge + PartsTotal;

    [Required, StringLength(50)]
    public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid

    public int RepairJobId { get; set; }
    [ForeignKey(nameof(RepairJobId))]
    public RepairJob RepairJob { get; set; } = null!;
}
