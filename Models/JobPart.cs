using System.ComponentModel.DataAnnotations.Schema;

namespace RepairShopManagement.Models;

public class JobPart
{
    public int Id { get; set; }
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; } // Historical price

    public int RepairJobId { get; set; }
    [ForeignKey(nameof(RepairJobId))]
    public RepairJob RepairJob { get; set; } = null!;

    public int SparePartId { get; set; }
    [ForeignKey(nameof(SparePartId))]
    public SparePart SparePart { get; set; } = null!;
}
