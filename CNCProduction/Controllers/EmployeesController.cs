using CNCProduction.Data;
using CNCProduction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CNCProduction.Controllers;

public class EmployeesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Employees.OrderBy(x => x.EmployeeCode).ToListAsync());
    public IActionResult Create() => View(new Employee());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Employee model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Employees.Add(model); await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Employees.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Employee model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        db.Update(model); await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Employees.FindAsync(id);
        if (item != null) { item.IsActive = false; await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
    //xóa
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Stop(int id)
    {
        var item = await db.Employees.FindAsync(id);
        if (item == null) return NotFound();

        db.Employees.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
