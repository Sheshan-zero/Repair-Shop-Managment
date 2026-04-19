using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;

namespace RepairShopManagement.Controllers;

[Authorize(Roles = "Admin")]
public class ExportController : Controller
{
    private readonly ApplicationDbContext _context;

    public ExportController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Export/Jobs
    public async Task<IActionResult> Jobs(DateTime? from, DateTime? to)
    {
        var query = _context.RepairJobs
            .Include(j => j.Device).ThenInclude(d => d.Customer)
            .Include(j => j.Technician)
            .AsQueryable();

        if (from.HasValue) query = query.Where(j => j.CreatedAt >= from.Value);
        if (to.HasValue) query = query.Where(j => j.CreatedAt <= to.Value.AddDays(1));

        var jobs = await query.OrderByDescending(j => j.CreatedAt).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Job ID,Customer,Phone,Device,Problem,Status,Technician,Estimated Cost,Created,Completed");
        foreach (var j in jobs)
        {
            sb.AppendLine($"{j.Id},\"{j.Device.Customer.FullName}\",\"{j.Device.Customer.PhoneNumber}\",\"{j.Device.Brand} {j.Device.Model}\",\"{j.ProblemDescription.Replace("\"", "'")}\",\"{j.Status}\",\"{j.Technician?.FullName ?? "Unassigned"}\",{j.EstimatedCost},{j.CreatedAt:yyyy-MM-dd},{j.CompletedAt?.ToString("yyyy-MM-dd") ?? ""}");
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"repair_jobs_{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    // GET: Export/Inventory
    public async Task<IActionResult> Inventory()
    {
        var parts = await _context.SpareParts.Include(s => s.Supplier).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Part ID,Name,Category,Stock,Price,Supplier");
        foreach (var p in parts)
        {
            sb.AppendLine($"{p.Id},\"{p.Name}\",\"{p.Category}\",{p.StockQuantity},{p.Price},\"{p.Supplier?.Name ?? "N/A"}\"");
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"inventory_{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    // GET: Export/Revenue
    public async Task<IActionResult> Revenue(DateTime? from, DateTime? to)
    {
        var query = _context.Invoices
            .Include(i => i.RepairJob).ThenInclude(j => j.Device).ThenInclude(d => d.Customer)
            .AsQueryable();

        if (from.HasValue) query = query.Where(i => i.GeneratedAt >= from.Value);
        if (to.HasValue) query = query.Where(i => i.GeneratedAt <= to.Value.AddDays(1));

        var invoices = await query.OrderByDescending(i => i.GeneratedAt).ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Invoice ID,Customer,Service Charge,Parts Total,Total,Payment Status,Date");
        foreach (var inv in invoices)
        {
            sb.AppendLine($"{inv.Id},\"{inv.RepairJob.Device.Customer.FullName}\",{inv.ServiceCharge},{inv.PartsTotal},{inv.TotalAmount},\"{inv.PaymentStatus}\",{inv.GeneratedAt:yyyy-MM-dd}");
        }

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", $"revenue_{DateTime.UtcNow:yyyyMMdd}.csv");
    }
}
