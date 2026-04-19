using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepairShopManagement.Models;

public class RepairNote
{
    public int Id { get; set; }

    [Required, StringLength(1000)]
    public string Note { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Type { get; set; } = "Note"; // Status Change, Diagnosis, Repair, Note

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int RepairJobId { get; set; }
    [ForeignKey(nameof(RepairJobId))]
    public RepairJob RepairJob { get; set; } = null!;

    public string? AuthorId { get; set; }
    [ForeignKey(nameof(AuthorId))]
    public ApplicationUser? Author { get; set; }
}
