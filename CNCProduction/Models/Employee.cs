using System.ComponentModel.DataAnnotations;

namespace CNCProduction.Models;

public class Employee
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string EmployeeCode { get; set; } = "";
    [Required, StringLength(120)] public string FullName { get; set; } = "";
    [StringLength(120)] public string? ChineseName { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
