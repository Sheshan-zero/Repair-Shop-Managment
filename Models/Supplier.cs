using System.ComponentModel.DataAnnotations;

namespace RepairShopManagement.Models;

public class Supplier
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ContactName { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [EmailAddress, StringLength(100)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    public ICollection<SparePart> SpareParts { get; set; } = new List<SparePart>();
}
