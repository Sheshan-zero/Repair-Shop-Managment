using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize(Roles = "Admin,Receptionist")]
public class AppointmentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AppointmentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Appointments
    public async Task<IActionResult> Index(string? status)
    {
        var query = _context.Appointments
            .Include(a => a.Customer)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(a => a.Status == status);
            ViewBag.StatusFilter = status;
        }

        return View(await query.OrderByDescending(a => a.ScheduledDate).ToListAsync());
    }

    // GET: Appointments/Create
    public async Task<IActionResult> Create()
    {
        await PopulateCustomers();
        return View();
    }

    // POST: Appointments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        ModelState.Remove("Customer");

        if (ModelState.IsValid)
        {
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateCustomers(appointment.CustomerId);
        return View(appointment);
    }

    // GET: Appointments/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null) return NotFound();
        await PopulateCustomers(appointment.CustomerId);
        return View(appointment);
    }

    // POST: Appointments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Appointment appointment)
    {
        if (id != appointment.Id) return NotFound();

        ModelState.Remove("Customer");

        if (ModelState.IsValid)
        {
            _context.Update(appointment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateCustomers(appointment.CustomerId);
        return View(appointment);
    }

    // POST: Appointments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment != null)
        {
            _context.Appointments.Remove(appointment);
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
