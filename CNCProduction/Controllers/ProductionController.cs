using CNCProduction.Data;
using CNCProduction.Models;
using CNCProduction.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CNCProduction.Controllers;

public class ProductionController(AppDbContext db, IProductionCalculator calculator) : Controller
{
    public async Task<IActionResult> Index()
    {
        var items = await db.ProductionRuns.Include(x => x.Employee).Include(x => x.Machine)
            .Include(x => x.Product).Include(x => x.HourlyRecords)
            .OrderByDescending(x => x.ProductionDate).ToListAsync();
        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View(new ProductionRun { StartAt = DateTime.Today.AddHours(7.5), EndAt = DateTime.Today.AddHours(19.5) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductionRun model)
    {
        if (model.EndAt <= model.StartAt) ModelState.AddModelError(nameof(model.EndAt), "Giờ kết thúc phải sau giờ bắt đầu.");
        if (!ModelState.IsValid) { await LoadLists(); return View(model); }

        var machine = await db.Machines.FindAsync(model.MachineId);
        var product = await db.Products.FindAsync(model.ProductId);
        if (machine is null || product is null) return NotFound();

        var cycle = model.CycleTimeSecondsOverride ?? (product.CycleTimeSeconds > 0 ? product.CycleTimeSeconds : machine.DefaultCycleTimeSeconds);
        var target = model.ManualShiftTarget ?? model.RequiredQuantity;
        model.HourlyRecords = calculator.BuildHourlyPlan(model.StartAt, model.EndAt, target, cycle);
        model.Status = "Running";
        db.ProductionRuns.Add(model);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var run = await db.ProductionRuns.Include(x => x.Employee).Include(x => x.Machine)
            .Include(x => x.Product).Include(x => x.Shift)
            .Include(x => x.HourlyRecords.OrderBy(h => h.StartAt)).Include(x => x.Notes)
            .FirstOrDefaultAsync(x => x.Id == id);
        return run is null ? NotFound() : View(run);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateHour(int id, int hourlyId, int actualQuantity, int plannedQuantity, string? note)
    {
        if (actualQuantity < 0 || plannedQuantity < 0) return BadRequest("Số lượng không được âm.");
        var row = await db.HourlyProductions.FirstOrDefaultAsync(x => x.Id == hourlyId && x.ProductionRunId == id);
        if (row is null) return NotFound();
        row.ActualQuantity = actualQuantity;
        row.PlannedQuantity = plannedQuantity;
        row.IsManuallyAdjusted = true;
        row.Note = note;

        // Automatically redistribute the remaining target over future, non-break,
        // non-manually-adjusted slots. The actual quantities remain operator-entered.
        var run = await db.ProductionRuns
            .Include(x => x.HourlyRecords.OrderBy(h => h.StartAt))
            .FirstOrDefaultAsync(x => x.Id == id);
        if (run is not null)
        {
            var ordered = run.HourlyRecords.OrderBy(x => x.StartAt).ToList();
            var currentIndex = ordered.FindIndex(x => x.Id == hourlyId);
            if (currentIndex >= 0)
                calculator.RebalanceRemaining(ordered, currentIndex + 1,
                    run.ManualShiftTarget ?? run.RequiredQuantity);
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(int id, string content, bool isImportant)
    {
        if (string.IsNullOrWhiteSpace(content)) return BadRequest("Nội dung ghi chú bắt buộc.");
        if (!await db.ProductionRuns.AnyAsync(x => x.Id == id)) return NotFound();
        db.SpecialNotes.Add(new SpecialNote { ProductionRunId = id, Content = content.Trim(), IsImportant = isImportant });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNote(int id, int noteId)
    {
        var note = await db.SpecialNotes.FirstOrDefaultAsync(x => x.Id == noteId && x.ProductionRunId == id);
        if (note != null) { db.SpecialNotes.Remove(note); await db.SaveChangesAsync(); }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadLists()
    {
        ViewBag.Employees = new SelectList(await db.Employees.Where(x => x.IsActive).ToListAsync(), "Id", "FullName");
        ViewBag.Machines = new SelectList(await db.Machines.Where(x => x.IsActive).ToListAsync(), "Id", "MachineCode");
        ViewBag.Products = new SelectList(await db.Products.Where(x => x.IsActive).ToListAsync(), "Id", "ProductCode");
        ViewBag.Shifts = new SelectList(await db.Shifts.Where(x => x.IsActive).ToListAsync(), "Id", "Name");
    }
}
