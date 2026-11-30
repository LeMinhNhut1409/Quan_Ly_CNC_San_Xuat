using System.ComponentModel.DataAnnotations;

namespace CNCProduction.Models;

public class Machine
{
    public int Id { get; set; }
    [Required, StringLength(40)] public string MachineCode { get; set; } = "";
    [Required, StringLength(100)] public string MachineName { get; set; } = "";
    [StringLength(80)] public string Area { get; set; } = "";
    [Range(0.01, 86400)] public decimal DefaultCycleTimeSeconds { get; set; } = 60;
    public bool IsActive { get; set; } = true;
}
