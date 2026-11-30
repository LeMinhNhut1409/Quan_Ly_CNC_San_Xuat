using System.ComponentModel.DataAnnotations;

namespace CNCProduction.Models;

public class ProductionRun
{
    public int Id { get; set; }
    [Required] public DateOnly ProductionDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public int ShiftId { get; set; }
    public Shift? Shift { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public int MachineId { get; set; }
    public Machine? Machine { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [Range(0, 10000000)] public int RequiredQuantity { get; set; }
    [Range(0, 10000000)] public int? ManualShiftTarget { get; set; }
    [Range(0.01, 86400)] public decimal? CycleTimeSecondsOverride { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public string Status { get; set; } = "Planned";
    public ICollection<HourlyProduction> HourlyRecords { get; set; } = new List<HourlyProduction>();
    public ICollection<SpecialNote> Notes { get; set; } = new List<SpecialNote>();
}
