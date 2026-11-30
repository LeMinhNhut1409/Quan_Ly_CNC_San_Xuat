namespace CNCProduction.Models
{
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

    public class ProductionReportViewModel
    {
        public string Period { get; set; } = "week"; // "week" hoặc "month"
        public DateTime RangeStart { get; set; }
        public DateTime RangeEnd { get; set; }

        // Tổng toàn bộ phận trong kỳ (tuần hoặc tháng)
        public int TotalRuns { get; set; }
        public int ActiveEmployees { get; set; }
        public decimal DepartmentTarget { get; set; }
        public decimal DepartmentActual { get; set; }
        public int DepartmentRate => DepartmentTarget <= 0
            ? 0
            : (int)Math.Round(DepartmentActual * 100m / DepartmentTarget);

        // Chi tiết từng nhân viên trong kỳ
        public List<EmployeeReportRow> Employees { get; set; } = new();
    }
}