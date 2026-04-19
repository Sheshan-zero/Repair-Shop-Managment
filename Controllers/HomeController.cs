using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Real stats from the database
        ViewBag.TotalRepairs = await _context.RepairJobs.CountAsync();
        ViewBag.ActiveJobs = await _context.RepairJobs.CountAsync(j =>
            j.Status != "Completed" && j.Status != "Delivered");
        ViewBag.CompletedJobs = await _context.RepairJobs.CountAsync(j =>
            j.Status == "Completed" || j.Status == "Delivered");
        ViewBag.TotalRevenue = await _context.Invoices
            .Where(i => i.PaymentStatus == "Paid")
            .SumAsync(i => i.ServiceCharge + i.PartsTotal);

        // Status counts
        ViewBag.InProgressCount = await _context.RepairJobs.CountAsync(j => j.Status == "In Progress" || j.Status == "Diagnosing");
        ViewBag.WaitingPartsCount = await _context.RepairJobs.CountAsync(j => j.Status == "Waiting for Parts");
        ViewBag.CompletedCount = await _context.RepairJobs.CountAsync(j => j.Status == "Completed");
        ViewBag.DeliveredCount = await _context.RepairJobs.CountAsync(j => j.Status == "Delivered");

        // Low stock items
        ViewBag.LowStockCount = await _context.SpareParts.CountAsync(s => s.StockQuantity <= 5);

        // Recent jobs
        ViewBag.RecentJobs = await _context.RepairJobs
            .Include(j => j.Device).ThenInclude(d => d.Customer)
            .Include(j => j.Technician)
            .OrderByDescending(j => j.CreatedAt)
            .Take(5)
            .ToListAsync();

        // Weekly repair data for chart (last 7 days)
        var today = DateTime.UtcNow.Date;
        var weekAgo = today.AddDays(-6);
        var dailyRepairs = await _context.RepairJobs
            .Where(j => j.CreatedAt >= weekAgo)
            .GroupBy(j => j.CreatedAt.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        var chartLabels = new List<string>();
        var chartData = new List<int>();
        for (int i = 0; i < 7; i++)
        {
            var date = weekAgo.AddDays(i);
            chartLabels.Add(date.ToString("ddd"));
            chartData.Add(dailyRepairs.FirstOrDefault(d => d.Date == date)?.Count ?? 0);
        }
        ViewBag.ChartLabels = chartLabels;
        ViewBag.ChartData = chartData;

        // Technician workload for bar chart
        var techWorkload = await _context.RepairJobs
            .Where(j => j.TechnicianId != null && j.Status != "Completed" && j.Status != "Delivered")
            .Include(j => j.Technician)
            .GroupBy(j => j.Technician!.FullName)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToListAsync();
        ViewBag.TechNames = techWorkload.Select(t => t.Name).ToList();
        ViewBag.TechCounts = techWorkload.Select(t => t.Count).ToList();

        // Customer & device counts
        ViewBag.TotalCustomers = await _context.Customers.CountAsync();
        ViewBag.TotalDevices = await _context.Devices.CountAsync();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
