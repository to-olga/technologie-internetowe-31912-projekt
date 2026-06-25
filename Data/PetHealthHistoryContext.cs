using Microsoft.EntityFrameworkCore;

namespace PetHealthHistory.Data;

public class PetHealthHistoryContext : DbContext
{
    public DbSet<Pet> Pets { get; set; }

    public DbSet<Event> Events { get; set; }

    public DbSet<LabTestResult> LabTestResults { get; set; }

    public PetHealthHistoryContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pet>().HasKey(p => p.Id);
        modelBuilder.Entity<Pet>().Property(p => p.Name).HasMaxLength(100);
        modelBuilder.Entity<Pet>().Property(p => p.Kind).HasMaxLength(100);
        modelBuilder.Entity<Pet>().Property(p => p.PetType).HasConversion<string>().HasMaxLength(10);
        modelBuilder.Entity<Pet>().HasMany(p => p.Events).WithOne().HasForeignKey(e => e.PetId);
        modelBuilder.Entity<Pet>().Navigation(p => p.Events).AutoInclude();

        modelBuilder.Entity<Event>().HasKey(e => e.Id);
        modelBuilder.Entity<Event>().Property(e => e.EventType).HasConversion<string>().HasMaxLength(10);
        modelBuilder.Entity<Event>().Property(e => e.Doctor).HasMaxLength(100);
        modelBuilder.Entity<Event>().Property(e => e.Clinic).HasMaxLength(100);
        modelBuilder.Entity<Event>().Property(e => e.Description).HasMaxLength(500);
        modelBuilder.Entity<Event>().Property(e => e.ProcedureName).HasMaxLength(100);
        modelBuilder.Entity<Event>().Property(e => e.LabName).HasMaxLength(100);
        modelBuilder.Entity<Event>().Property(e => e.OrderedBy).HasMaxLength(100);
        modelBuilder.Entity<Event>().HasMany(e => e.Results).WithOne().HasForeignKey(r => r.LabTestId);
        modelBuilder.Entity<Event>().Navigation(e => e.Results).AutoInclude();
    }
}
