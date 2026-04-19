using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

namespace RepairShopManagement.Controllers;

[Authorize(Roles = "Admin,Technician")]
public class InventoryController : Controller
{
    private readonly ApplicationDbContext _context;

    public InventoryController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Inventory
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.SpareParts.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(s => s.Name.Contains(search) || s.Category.Contains(search));
            ViewBag.Search = search;
        }

        return View(await query.OrderBy(s => s.Name).ToListAsync());
    }

    // GET: Inventory/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Inventory/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SparePart part)
    {
        if (ModelState.IsValid)
        {
            _context.SpareParts.Add(part);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(part);
    }

    // GET: Inventory/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var part = await _context.SpareParts.FindAsync(id);
        if (part == null) return NotFound();
        return View(part);
    }

    // POST: Inventory/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SparePart part)
    {
        if (id != part.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(part);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(part);
    }

    // POST: Inventory/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var part = await _context.SpareParts.FindAsync(id);
        if (part != null)
        {
            _context.SpareParts.Remove(part);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
