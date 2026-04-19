using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Models;

namespace RepairShopManagement.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Device> Devices { get; set; }
    public DbSet<RepairJob> RepairJobs { get; set; }
    public DbSet<SparePart> SpareParts { get; set; }
    public DbSet<JobPart> JobParts { get; set; }
    public DbSet<Invoice> Invoices { get; set; }

    // Phase 2
    public DbSet<RepairNote> RepairNotes { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<ShopSettings> ShopSettings { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<DeviceAttachment> DeviceAttachments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
