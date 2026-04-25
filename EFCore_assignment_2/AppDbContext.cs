using EFCore_assignment_2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace EFCore_assignment_2;


internal class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=.;Database=EFCore_Assignment_2;Trusted_Connection=True;TrustServerCertificate = true")
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging();
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Entity<RegisterationInfo>(entity =>
        {
            entity.Property(reg => reg.EditedAt)
                  .HasDefaultValueSql("GETUTCDATE()");
        });
        modelBuilder.Entity<Event>(entity =>
        {
            entity.Property<DateTime>("CreatedAt");
            entity.Property<DateTime>("UpdatedAt");
        });
    }
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<RegisterationInfo> RegisterationInfo { get; set; }
}
