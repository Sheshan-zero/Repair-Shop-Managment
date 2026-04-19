using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public NotificationsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Notifications
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Index", "Home");

        var notifications = await _context.Notifications
            .Where(n => n.UserId == user.Id)
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .ToListAsync();

        return View(notifications);
    }

    // GET: Notifications/GetUnreadCount (AJAX)
    [HttpGet]
    public async Task<IActionResult> GetUnreadCount()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { count = 0 });

        var count = await _context.Notifications
            .CountAsync(n => n.UserId == user.Id && !n.IsRead);

        return Json(new { count });
    }

    // GET: Notifications/GetRecent (AJAX)
    [HttpGet]
    public async Task<IActionResult> GetRecent()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { notifications = Array.Empty<object>() });

        var notifications = await _context.Notifications
            .Where(n => n.UserId == user.Id)
            .OrderByDescending(n => n.CreatedAt)
            .Take(5)
            .Select(n => new { n.Id, n.Title, n.Message, n.Type, n.Link, n.IsRead, CreatedAt = n.CreatedAt.ToString("MMM d, h:mm tt") })
            .ToListAsync();

        return Json(new { notifications });
    }

    // POST: Notifications/MarkRead/5
    [HttpPost]
    public async Task<IActionResult> MarkRead(int id)
    {
        var notification = await _context.Notifications.FindAsync(id);
        if (notification != null)
        {
            notification.IsRead = true;
            await _context.SaveChangesAsync();
        }

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true });

        return RedirectToAction(nameof(Index));
    }

    // POST: Notifications/MarkAllRead
    [HttpPost]
    public async Task<IActionResult> MarkAllRead()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction(nameof(Index));

        await _context.Notifications
            .Where(n => n.UserId == user.Id && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return Json(new { success = true });

        return RedirectToAction(nameof(Index));
    }

    // Helper: Create a notification (call from other controllers)
    public static async Task CreateNotification(ApplicationDbContext context, string userId, string title, string message, string type = "Info", string? link = null)
    {
        context.Notifications.Add(new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            Link = link,
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();
    }

    // Helper: Notify all users in a role
    public static async Task NotifyRole(ApplicationDbContext context, UserManager<ApplicationUser> userManager, string role, string title, string message, string type = "Info", string? link = null)
    {
        var users = await userManager.GetUsersInRoleAsync(role);
        foreach (var user in users)
        {
            context.Notifications.Add(new Notification
            {
                UserId = user.Id,
                Title = title,
                Message = message,
                Type = type,
                Link = link,
                CreatedAt = DateTime.UtcNow
            });
        }
        await context.SaveChangesAsync();
    }
}
