namespace CNCProduction.Models;

public class ProductionReportViewModel
{
    public string Period { get; set; } = "day";
    public DateTime RangeStart { get; set; }
    public DateTime RangeEnd { get; set; }

    public int TotalRuns { get; set; }
    public int ActiveEmployees { get; set; }
    public decimal DepartmentTarget { get; set; }
    public decimal DepartmentActual { get; set; }

    public int DepartmentRate => DepartmentTarget <= 0
        ? 0
        : (int)Math.Round(DepartmentActual * 100m / DepartmentTarget);

    public List<EmployeeReportRow> Employees { get; set; } = new();
}

public class EmployeeReportRow
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int RunCount { get; set; }
    public decimal TargetQuantity { get; set; }
    public decimal ActualQuantity { get; set; }

    public int CompletionRate => TargetQuantity <= 0
        ? 0
        : (int)Math.Round(ActualQuantity * 100m / TargetQuantity);
}