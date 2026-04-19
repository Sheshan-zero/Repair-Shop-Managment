using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RepairShopManagement.Models;

public class ShopSettings
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string ShopName { get; set; } = "RepairApp";

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [EmailAddress, StringLength(100)]
    public string? Email { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal TaxRate { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DefaultServiceCharge { get; set; } = 50.00m;

    [StringLength(10)]
    public string InvoicePrefix { get; set; } = "INV";

    [StringLength(5)]
    public string CurrencySymbol { get; set; } = "Rs.";
}
