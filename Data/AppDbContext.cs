using Microsoft.EntityFrameworkCore;

namespace MiniIntegration.Data;

/// <summary>
/// EF Core DbContext for the integration database.
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Student>()
            .HasIndex(s => s.StudentId)
            .IsUnique();

        modelBuilder.Entity<Enrollment>()
            .HasIndex(e => e.EnrollmentId)
            .IsUnique();
    }
}
