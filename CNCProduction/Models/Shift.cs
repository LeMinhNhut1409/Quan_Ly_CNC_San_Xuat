using System.ComponentModel.DataAnnotations;

namespace CNCProduction.Models;

public class Shift
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Name { get; set; } = "Ca sáng";
    [Required] public TimeOnly StartTime { get; set; } = new(7, 30);
    [Required] public TimeOnly EndTime { get; set; } = new(19, 30);
    public bool IsOvernight { get; set; }
    public bool IsActive { get; set; } = true;
}
