using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize]
public class RepairNotesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public RepairNotesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // POST: RepairNotes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int repairJobId, string note, string type)
    {
        if (string.IsNullOrWhiteSpace(note)) return RedirectToAction("Details", "RepairJobs", new { id = repairJobId });

        var user = await _userManager.GetUserAsync(User);

        var repairNote = new RepairNote
        {
            RepairJobId = repairJobId,
            Note = note,
            Type = string.IsNullOrEmpty(type) ? "Note" : type,
            AuthorId = user?.Id,
            CreatedAt = DateTime.UtcNow
        };

        _context.RepairNotes.Add(repairNote);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "RepairJobs", new { id = repairJobId });
    }

    // POST: RepairNotes/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var note = await _context.RepairNotes.FindAsync(id);
        if (note != null)
        {
            var jobId = note.RepairJobId;
            _context.RepairNotes.Remove(note);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "RepairJobs", new { id = jobId });
        }
        return NotFound();
    }
}
