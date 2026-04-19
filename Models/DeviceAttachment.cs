using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepairShopManagement.Models;

public class DeviceAttachment
{
    public int Id { get; set; }

    [Required, StringLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string FilePath { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public int RepairJobId { get; set; }
    [ForeignKey(nameof(RepairJobId))]
    public RepairJob RepairJob { get; set; } = null!;
}
