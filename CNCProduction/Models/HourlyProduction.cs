using System.ComponentModel.DataAnnotations;

namespace CNCProduction.Models;

public class HourlyProduction
{
    public int Id { get; set; }
    public int ProductionRunId { get; set; }
    public ProductionRun? ProductionRun { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    [Range(0, 10000000)] public int PlannedQuantity { get; set; }
    [Range(0, 10000000)] public int ActualQuantity { get; set; }
    public bool IsBreak { get; set; }
    public bool IsManuallyAdjusted { get; set; }
    [StringLength(500)] public string? Note { get; set; }
}
