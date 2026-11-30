using System.ComponentModel.DataAnnotations;

namespace CNCProduction.Models;

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string ProductCode { get; set; } = "";
    [Required, StringLength(150)] public string ProductName { get; set; } = "";
    [Range(0.01, 86400)] public decimal CycleTimeSeconds { get; set; } = 60;
    [StringLength(500)] public string? DefaultSpecialInstructions { get; set; }
    public bool IsActive { get; set; } = true;
}
