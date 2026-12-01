using CNCProduction.Data;
using CNCProduction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CNCProduction.Controllers;

public class ProductsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Products.OrderBy(x => x.ProductCode).ToListAsync());
    public IActionResult Create() => View(new Product());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product model)
    {
        if (!ModelState.IsValid) return View(model);
        db.Products.Add(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.Products.FindAsync(id); return item is null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);
        db.Update(model); await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.Products.FindAsync(id);
        if (item != null) { item.IsActive = false; await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
    //xóa
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Stop(int id)
    {
        var item = await db.Products.FindAsync(id);
        if (item == null) return NotFound();

        db.Products.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
