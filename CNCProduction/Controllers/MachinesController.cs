using CNCProduction.Data;
using CNCProduction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CNCProduction.Controllers;

public class MachinesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Machines.OrderBy(x => x.Area).ThenBy(x => x.MachineCode).ToListAsync());
    public IActionResult Create() => View(new Machine());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Machine model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Machines.Add(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Machines.FindAsync(id); return item is null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Machine model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        db.Update(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Machines.FindAsync(id);
        if (item != null) { item.IsActive = false; await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
    //xóa
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Stop(int id)
    {
        var item = await db.Machines.FindAsync(id);
        if (item == null) return NotFound();

        db.Machines.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
