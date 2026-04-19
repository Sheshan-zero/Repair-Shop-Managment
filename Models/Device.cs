using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepairShopManagement.Models;

public class Device
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string DeviceType { get; set; } = string.Empty; // e.g., Laptop, Desktop, Phone

    [Required, StringLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Model { get; set; } = string.Empty;

    [StringLength(100)]
    public string? SerialNumber { get; set; }

    public int CustomerId { get; set; }
    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; } = null!;

    public ICollection<RepairJob> RepairJobs { get; set; } = new List<RepairJob>();
}
