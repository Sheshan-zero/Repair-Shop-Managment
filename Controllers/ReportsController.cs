using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;

namespace RepairShopManagement.Controllers;

[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Summary stats
        ViewBag.TotalCustomers = await _context.Customers.CountAsync();
        ViewBag.TotalDevices = await _context.Devices.CountAsync();
        ViewBag.TotalJobs = await _context.RepairJobs.CountAsync();
        ViewBag.TotalInvoices = await _context.Invoices.CountAsync();
        ViewBag.TotalParts = await _context.SpareParts.CountAsync();

        // Revenue breakdown
        ViewBag.TotalRevenue = await _context.Invoices
            .SumAsync(i => i.ServiceCharge + i.PartsTotal);
        ViewBag.PaidRevenue = await _context.Invoices
            .Where(i => i.PaymentStatus == "Paid")
            .SumAsync(i => i.ServiceCharge + i.PartsTotal);
        ViewBag.PendingRevenue = await _context.Invoices
            .Where(i => i.PaymentStatus == "Pending")
            .SumAsync(i => i.ServiceCharge + i.PartsTotal);

        // Status distribution
        ViewBag.ReceivedCount = await _context.RepairJobs.CountAsync(j => j.Status == "Received");
        ViewBag.DiagnosingCount = await _context.RepairJobs.CountAsync(j => j.Status == "Diagnosing");
        ViewBag.InProgressCount = await _context.RepairJobs.CountAsync(j => j.Status == "In Progress");
        ViewBag.WaitingCount = await _context.RepairJobs.CountAsync(j => j.Status == "Waiting for Parts");
        ViewBag.CompletedCount = await _context.RepairJobs.CountAsync(j => j.Status == "Completed");
        ViewBag.DeliveredCount = await _context.RepairJobs.CountAsync(j => j.Status == "Delivered");

        // Monthly revenue (last 6 months)
        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-5);
        var monthlyRevenue = await _context.Invoices
            .Where(i => i.GeneratedAt >= new DateTime(sixMonthsAgo.Year, sixMonthsAgo.Month, 1))
            .GroupBy(i => new { i.GeneratedAt.Year, i.GeneratedAt.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(i => i.ServiceCharge + i.PartsTotal) })
            .OrderBy(g => g.Year).ThenBy(g => g.Month)
            .ToListAsync();

        var revenueLabels = new List<string>();
        var revenueData = new List<decimal>();
        for (int i = 0; i < 6; i++)
        {
            var date = sixMonthsAgo.AddMonths(i);
            revenueLabels.Add(date.ToString("MMM yyyy"));
            var match = monthlyRevenue.FirstOrDefault(m => m.Year == date.Year && m.Month == date.Month);
            revenueData.Add(match?.Total ?? 0);
        }
        ViewBag.RevenueLabels = revenueLabels;
        ViewBag.RevenueData = revenueData;

        // Device type breakdown
        var deviceTypes = await _context.Devices
            .GroupBy(d => d.DeviceType)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();
        ViewBag.DeviceTypeLabels = deviceTypes.Select(d => d.Type).ToList();
        ViewBag.DeviceTypeCounts = deviceTypes.Select(d => d.Count).ToList();

        // Top categories of parts used
        var topParts = await _context.SpareParts
            .OrderBy(s => s.StockQuantity)
            .Take(5)
            .ToListAsync();
        ViewBag.TopParts = topParts;

        return View();
    }
}
