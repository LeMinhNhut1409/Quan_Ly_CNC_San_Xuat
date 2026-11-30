using CNCProduction.Models;
using Microsoft.EntityFrameworkCore;

namespace CNCProduction.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Shift> Shifts => Set<Shift>();
    public DbSet<ProductionRun> ProductionRuns => Set<ProductionRun>();
    public DbSet<HourlyProduction> HourlyProductions => Set<HourlyProduction>();
    public DbSet<SpecialNote> SpecialNotes => Set<SpecialNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasIndex(x => x.EmployeeCode).IsUnique();
        modelBuilder.Entity<Machine>().HasIndex(x => x.MachineCode).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(x => x.ProductCode).IsUnique();
        modelBuilder.Entity<ProductionRun>().HasMany(x => x.HourlyRecords)
            .WithOne(x => x.ProductionRun).HasForeignKey(x => x.ProductionRunId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<ProductionRun>().HasMany(x => x.Notes)
            .WithOne(x => x.ProductionRun).HasForeignKey(x => x.ProductionRunId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<HourlyProduction>().HasIndex(x => new { x.ProductionRunId, x.StartAt }).IsUnique();
        base.OnModelCreating(modelBuilder);
    }
}
