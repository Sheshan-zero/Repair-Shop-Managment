using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize(Roles = "Admin,Receptionist")]
public class DevicesController : Controller
{
    private readonly ApplicationDbContext _context;

    public DevicesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Devices
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Devices
            .Include(d => d.Customer)
            .Include(d => d.RepairJobs)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(d => d.Brand.Contains(search)
                || d.Model.Contains(search)
                || d.Customer.FullName.Contains(search)
                || (d.SerialNumber != null && d.SerialNumber.Contains(search)));
            ViewBag.Search = search;
        }

        return View(await query.OrderByDescending(d => d.Id).ToListAsync());
    }

    // GET: Devices/Create
    public async Task<IActionResult> Create(int? customerId)
    {
        await PopulateCustomers(customerId);
        return View();
    }

    // POST: Devices/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Device device)
    {
        ModelState.Remove("Customer");

        if (ModelState.IsValid)
        {
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateCustomers(device.CustomerId);
        return View(device);
    }

    // GET: Devices/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var device = await _context.Devices.FindAsync(id);
        if (device == null) return NotFound();
        await PopulateCustomers(device.CustomerId);
        return View(device);
    }

    // POST: Devices/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Device device)
    {
        if (id != device.Id) return NotFound();

        ModelState.Remove("Customer");

        if (ModelState.IsValid)
        {
            _context.Update(device);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateCustomers(device.CustomerId);
        return View(device);
    }

    // POST: Devices/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var device = await _context.Devices.FindAsync(id);
        if (device != null)
        {
            _context.Devices.Remove(device);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCustomers(int? selectedId = null)
    {
        var customers = await _context.Customers.OrderBy(c => c.FullName).ToListAsync();
        ViewBag.CustomerId = new SelectList(customers, "Id", "FullName", selectedId);
    }
}
