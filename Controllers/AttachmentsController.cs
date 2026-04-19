using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize]
public class AttachmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public AttachmentsController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(int repairJobId, IFormFile file, string? description)
    {
        if (file == null || file.Length == 0)
            return RedirectToAction("Details", "RepairJobs", new { id = repairJobId });

        // Validate file size (5MB max)
        if (file.Length > 5 * 1024 * 1024)
            return RedirectToAction("Details", "RepairJobs", new { id = repairJobId });

        // Validate file extension
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf", ".doc", ".docx" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(ext))
            return RedirectToAction("Details", "RepairJobs", new { id = repairJobId });

        // Create uploads directory
        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsDir))
            Directory.CreateDirectory(uploadsDir);

        // Save file with unique name
        var uniqueName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsDir, uniqueName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var attachment = new DeviceAttachment
        {
            RepairJobId = repairJobId,
            FileName = file.FileName,
            FilePath = $"/uploads/{uniqueName}",
            Description = description,
            UploadedAt = DateTime.UtcNow
        };

        _context.DeviceAttachments.Add(attachment);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "RepairJobs", new { id = repairJobId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var attachment = await _context.DeviceAttachments.FindAsync(id);
        if (attachment != null)
        {
            // Delete physical file
            var fullPath = Path.Combine(_env.WebRootPath, attachment.FilePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);

            var jobId = attachment.RepairJobId;
            _context.DeviceAttachments.Remove(attachment);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "RepairJobs", new { id = jobId });
        }
        return NotFound();
    }
}
