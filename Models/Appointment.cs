using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepairShopManagement.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string DeviceType { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string ProblemSummary { get; set; } = string.Empty;

    [Required]
    public DateTime ScheduledDate { get; set; }

    [Required, StringLength(20)]
    public string TimeSlot { get; set; } = "Morning"; // Morning, Afternoon, Evening

    [Required, StringLength(30)]
    public string Status { get; set; } = "Pending"; // Pending, Confirmed, Completed, Cancelled

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; } = null!;
}
