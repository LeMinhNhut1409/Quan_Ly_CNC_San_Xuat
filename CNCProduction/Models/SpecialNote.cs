using System.ComponentModel.DataAnnotations;

namespace CNCProduction.Models;

public class SpecialNote
{
    public int Id { get; set; }
    public int ProductionRunId { get; set; }
    public ProductionRun? ProductionRun { get; set; }
    [Required, StringLength(1000)] public string Content { get; set; } = "";
    public bool IsImportant { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
