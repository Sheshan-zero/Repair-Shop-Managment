using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepairShopManagement.Models;

public class RepairJob
{
    public int Id { get; set; }

    [Required, StringLength(500)]
    public string ProblemDescription { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Status { get; set; } = "Received"; // Received, Diagnosing, In Progress, Waiting for Parts, Completed, Delivered

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    public string? TechnicianId { get; set; }
    [ForeignKey(nameof(TechnicianId))]
    public ApplicationUser? Technician { get; set; }

    public int DeviceId { get; set; }
    [ForeignKey(nameof(DeviceId))]
    public Device Device { get; set; } = null!;

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedCost { get; set; }

    public ICollection<JobPart> JobParts { get; set; } = new List<JobPart>();
    public ICollection<RepairNote> RepairNotes { get; set; } = new List<RepairNote>();
    public ICollection<DeviceAttachment> Attachments { get; set; } = new List<DeviceAttachment>();
    public Invoice? Invoice { get; set; }
}
