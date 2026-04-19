using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize(Roles = "Admin,Receptionist")]
public class InvoicesController : Controller
{
    private readonly ApplicationDbContext _context;

    public InvoicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Invoices
    public async Task<IActionResult> Index(string? paymentStatus)
    {
        var query = _context.Invoices
            .Include(i => i.RepairJob)
                .ThenInclude(r => r.Device)
                    .ThenInclude(d => d.Customer)
            .AsQueryable();

        if (!string.IsNullOrEmpty(paymentStatus))
        {
            query = query.Where(i => i.PaymentStatus == paymentStatus);
            ViewBag.PaymentFilter = paymentStatus;
        }

        return View(await query.OrderByDescending(i => i.GeneratedAt).ToListAsync());
    }

    // GET: Invoices/Create
    public async Task<IActionResult> Create(int? repairJobId)
    {
        // Only allow completed jobs that don't have an invoice yet
        var eligibleJobs = await _context.RepairJobs
            .Include(r => r.Device).ThenInclude(d => d.Customer)
            .Include(r => r.Invoice)
            .Where(r => r.Invoice == null && (r.Status == "Completed" || r.Status == "Delivered"))
            .ToListAsync();

        ViewBag.RepairJobId = new SelectList(
            eligibleJobs.Select(j => new { j.Id, Display = $"Job #{j.Id} — {j.Device.Customer.FullName} ({j.Device.Brand} {j.Device.Model})" }),
            "Id", "Display", repairJobId
        );

        // Pre-populate if coming from a specific job
        if (repairJobId.HasValue)
        {
            var job = eligibleJobs.FirstOrDefault(j => j.Id == repairJobId);
            if (job != null)
            {
                return View(new Invoice { RepairJobId = job.Id, ServiceCharge = job.EstimatedCost });
            }
        }

        return View();
    }

    // POST: Invoices/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Invoice invoice)
    {
        // Navigation property is not posted from the form
        ModelState.Remove("RepairJob");

        if (ModelState.IsValid)
        {
            // Calculate parts total from associated JobParts
            var jobParts = await _context.JobParts
                .Where(jp => jp.RepairJobId == invoice.RepairJobId)
                .ToListAsync();

            invoice.PartsTotal = jobParts.Sum(jp => jp.Quantity * jp.UnitPrice);
            invoice.GeneratedAt = DateTime.UtcNow;

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = invoice.Id });
        }

        // Repopulate dropdown on error
        var eligibleJobs = await _context.RepairJobs
            .Include(r => r.Device).ThenInclude(d => d.Customer)
            .Include(r => r.Invoice)
            .Where(r => r.Invoice == null)
            .ToListAsync();

        ViewBag.RepairJobId = new SelectList(
            eligibleJobs.Select(j => new { j.Id, Display = $"Job #{j.Id} — {j.Device.Customer.FullName}" }),
            "Id", "Display"
        );

        return View(invoice);
    }

    // GET: Invoices/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var invoice = await _context.Invoices
            .Include(i => i.RepairJob)
                .ThenInclude(r => r.Device)
                    .ThenInclude(d => d.Customer)
            .Include(i => i.RepairJob)
                .ThenInclude(r => r.JobParts)
                    .ThenInclude(jp => jp.SparePart)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice == null) return NotFound();
        return View(invoice);
    }

    // POST: Invoices/MarkPaid/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkPaid(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice != null)
        {
            invoice.PaymentStatus = "Paid";
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
