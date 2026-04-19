using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize(Roles = "Admin")]
public class SettingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public SettingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Settings
    public async Task<IActionResult> Index()
    {
        var settings = await _context.ShopSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new ShopSettings();
            _context.ShopSettings.Add(settings);
            await _context.SaveChangesAsync();
        }
        return View(settings);
    }

    // POST: Settings
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ShopSettings model)
    {
        if (ModelState.IsValid)
        {
            var settings = await _context.ShopSettings.FirstOrDefaultAsync();
            if (settings != null)
            {
                settings.ShopName = model.ShopName;
                settings.Address = model.Address;
                settings.Phone = model.Phone;
                settings.Email = model.Email;
                settings.TaxRate = model.TaxRate;
                settings.DefaultServiceCharge = model.DefaultServiceCharge;
                settings.InvoicePrefix = model.InvoicePrefix;
                settings.CurrencySymbol = model.CurrencySymbol;
                await _context.SaveChangesAsync();
            }
            ViewBag.Success = "Settings saved successfully.";
        }
        return View(model);
    }
}
