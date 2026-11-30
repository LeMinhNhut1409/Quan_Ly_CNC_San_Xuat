using CNCProduction.Data;
using CNCProduction.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CNCProduction.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string reportPeriod = "week")
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // --- 1. Dữ liệu tổng quan hôm nay ---
            var todayRuns = await _context.ProductionRuns
                .Include(r => r.Employee)
                .Include(r => r.Machine)
                .Include(r => r.Product)
                .Include(r => r.HourlyRecords)
                .Where(r => r.ProductionDate == today)
                .OrderBy(r => r.Id)
                .ToListAsync();

            ViewBag.Runs = todayRuns;
            ViewBag.RunCount = todayRuns.Count;
            ViewBag.Target = todayRuns.Sum(r => (decimal)(r.ManualShiftTarget ?? r.RequiredQuantity));
            ViewBag.Actual = todayRuns.Sum(r => r.HourlyRecords?.Sum(h => (decimal)h.ActualQuantity) ?? 0m);

            // --- 2. Báo cáo Tuần / Tháng theo nhân viên & tổng bộ phận ---
            var report = await BuildProductionReportAsync(today, reportPeriod);
            ViewBag.Report = report;

            return View();
        }

        private async Task<ProductionReportViewModel> BuildProductionReportAsync(DateOnly anchorDate, string period)
        {
            var normalizedPeriod = string.Equals(period, "month", StringComparison.OrdinalIgnoreCase)
                ? "month"
                : "week";

            DateOnly startDate;
            DateOnly endDate;

            if (normalizedPeriod == "month")
            {
                startDate = new DateOnly(anchorDate.Year, anchorDate.Month, 1);
                endDate = startDate.AddMonths(1).AddDays(-1);
            }
            else
            {
                // Tuần bắt đầu từ Thứ Hai (Monday) đến Chủ Nhật (Sunday)
                int diffToMonday = ((int)anchorDate.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
                startDate = anchorDate.AddDays(-diffToMonday);
                endDate = startDate.AddDays(6);
            }

            var runsInRange = await _context.ProductionRuns
                .Include(r => r.Employee)
                .Include(r => r.HourlyRecords)
                .Where(r => r.ProductionDate >= startDate && r.ProductionDate <= endDate)
                .ToListAsync();

            var employeeRows = runsInRange
                .GroupBy(r => r.EmployeeId)
                .Select(g =>
                {
                    var firstEmp = g.First().Employee;
                    var targetSum = g.Sum(r => (decimal)(r.ManualShiftTarget ?? r.RequiredQuantity));
                    var actualSum = g.Sum(r => r.HourlyRecords?.Sum(h => (decimal)h.ActualQuantity) ?? 0m);

                    return new EmployeeReportRow
                    {
                        EmployeeId = g.Key,
                        EmployeeName = firstEmp?.FullName ?? $"NV #{g.Key}",
                        Department = firstEmp?.GetType().GetProperty("Department")?.GetValue(firstEmp)?.ToString() ?? "CNC",
                        RunCount = g.Count(),
                        TargetQuantity = targetSum,
                        ActualQuantity = actualSum
                    };
                })
                .OrderByDescending(x => x.ActualQuantity)
                .ThenBy(x => x.EmployeeName)
                .ToList();

            return new ProductionReportViewModel
            {
                Period = normalizedPeriod,
                RangeStart = startDate.ToDateTime(TimeOnly.MinValue),
                RangeEnd = endDate.ToDateTime(TimeOnly.MinValue),
                TotalRuns = runsInRange.Count,
                ActiveEmployees = employeeRows.Count,
                DepartmentTarget = employeeRows.Sum(x => x.TargetQuantity),
                DepartmentActual = employeeRows.Sum(x => x.ActualQuantity),
                Employees = employeeRows
            };
        }
    }
}