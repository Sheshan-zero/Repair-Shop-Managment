using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize]
public class RepairJobsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public RepairJobsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: RepairJobs
    public async Task<IActionResult> Index(string? status, string? search, string? technicianId, DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.RepairJobs
            .Include(r => r.Device)
                .ThenInclude(d => d.Customer)
            .Include(r => r.Technician)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(r => r.Status == status);
            ViewBag.StatusFilter = status;
        }

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(r => r.Device.Customer.FullName.Contains(search)
                || r.Device.Brand.Contains(search)
                || r.Device.Model.Contains(search)
                || r.ProblemDescription.Contains(search));
            ViewBag.Search = search;
        }

        if (!string.IsNullOrEmpty(technicianId))
        {
            query = query.Where(r => r.TechnicianId == technicianId);
            ViewBag.TechnicianFilter = technicianId;
        }

        if (fromDate.HasValue)
        {
            query = query.Where(r => r.CreatedAt >= fromDate.Value);
            ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
        }

        if (toDate.HasValue)
        {
            query = query.Where(r => r.CreatedAt <= toDate.Value.AddDays(1));
            ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");
        }

        ViewBag.Statuses = new[] { "Received", "Diagnosing", "In Progress", "Waiting for Parts", "Completed", "Delivered" };

        // For technician filter dropdown
        var technicians = await _context.Users.ToListAsync();
        ViewBag.Technicians = technicians;

        return View(await query.OrderByDescending(r => r.CreatedAt).ToListAsync());
    }

    // GET: RepairJobs/Create
    public async Task<IActionResult> Create()
    {
        await PopulateDropdowns();
        return View();
    }

    // POST: RepairJobs/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RepairJob job)
    {
        // Navigation properties are not posted from the form
        ModelState.Remove("Device");
        ModelState.Remove("Technician");

        if (ModelState.IsValid)
        {
            job.CreatedAt = DateTime.UtcNow;
            _context.RepairJobs.Add(job);
            await _context.SaveChangesAsync();

            // Notify assigned technician
            if (!string.IsNullOrEmpty(job.TechnicianId))
            {
                await NotificationsController.CreateNotification(_context, job.TechnicianId,
                    "New Job Assigned",
                    $"You have been assigned repair job #{job.Id}.",
                    "Info",
                    $"/RepairJobs/Details/{job.Id}");
            }

            return RedirectToAction(nameof(Index));
        }
        await PopulateDropdowns();
        return View(job);
    }

    // GET: RepairJobs/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var job = await _context.RepairJobs
            .Include(r => r.Device)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (job == null) return NotFound();
        await PopulateDropdowns();
        return View(job);
    }

    // POST: RepairJobs/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RepairJob job)
    {
        if (id != job.Id) return NotFound();

        // Navigation properties are not posted from the form — remove their validation errors
        ModelState.Remove("Device");
        ModelState.Remove("Technician");

        if (ModelState.IsValid)
        {
            // Get the old status for comparison
            var oldJob = await _context.RepairJobs.AsNoTracking().FirstOrDefaultAsync(j => j.Id == id);
            var oldStatus = oldJob?.Status;

            if (job.Status == "Completed" && job.CompletedAt == null)
                job.CompletedAt = DateTime.UtcNow;
            if (job.Status == "Delivered" && job.DeliveredAt == null)
                job.DeliveredAt = DateTime.UtcNow;

            _context.Update(job);
            await _context.SaveChangesAsync();

            // Auto-create activity note on status change
            if (oldStatus != null && oldStatus != job.Status)
            {
                var user = await _userManager.GetUserAsync(User);
                _context.RepairNotes.Add(new RepairNote
                {
                    RepairJobId = job.Id,
                    Note = $"Status changed from \"{oldStatus}\" to \"{job.Status}\"",
                    Type = "Status Change",
                    AuthorId = user?.Id,
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();

                // Notify technician of status change
                if (!string.IsNullOrEmpty(job.TechnicianId))
                {
                    await NotificationsController.CreateNotification(_context, job.TechnicianId,
                        "Job Status Updated",
                        $"Job #{job.Id} status changed to \"{job.Status}\".",
                        job.Status == "Completed" ? "Success" : "Info",
                        $"/RepairJobs/Details/{job.Id}");
                }

                // Notify admins when job is completed
                if (job.Status == "Completed")
                {
                    await NotificationsController.NotifyRole(_context, _userManager, "Admin",
                        "Job Completed",
                        $"Repair job #{job.Id} has been completed.",
                        "Success",
                        $"/RepairJobs/Details/{job.Id}");
                }
            }

            return RedirectToAction(nameof(Index));
        }
        await PopulateDropdowns();
        return View(job);
    }

    // GET: RepairJobs/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var job = await _context.RepairJobs
            .Include(r => r.Device).ThenInclude(d => d.Customer)
            .Include(r => r.Technician)
            .Include(r => r.JobParts).ThenInclude(jp => jp.SparePart)
            .Include(r => r.RepairNotes).ThenInclude(n => n.Author)
            .Include(r => r.Attachments)
            .Include(r => r.Invoice)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (job == null) return NotFound();
        return View(job);
    }

    // POST: RepairJobs/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var job = await _context.RepairJobs.FindAsync(id);
        if (job != null)
        {
            _context.RepairJobs.Remove(job);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdowns()
    {
        var devices = await _context.Devices.Include(d => d.Customer).ToListAsync();
        ViewBag.DeviceId = new SelectList(
            devices.Select(d => new { d.Id, Display = $"{d.Customer.FullName} — {d.Brand} {d.Model}" }),
            "Id", "Display"
        );

        var technicians = await _context.Users.ToListAsync();
        ViewBag.TechnicianId = new SelectList(
            technicians.Select(t => new { t.Id, t.FullName }),
            "Id", "FullName"
        );

        ViewBag.Statuses = new SelectList(new[] { "Received", "Diagnosing", "In Progress", "Waiting for Parts", "Completed", "Delivered" });
    }
}
