using Microsoft.EntityFrameworkCore;
using WongaAssessment.Core.Entities;

namespace WongaAssessment.Infrastructure.Data;

/// <summary>
/// Database context for the app. Connects entities to PostgreSQL and handles saving/loading data.
/// </summary>
public class ApplicationDbContext : DbContext
{
    /// <summary>
    /// Constructor. Connection string comes from appsettings.
    /// </summary>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Users table.
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Configures the User entity: primary key, unique email, max lengths.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.Email)
                .IsUnique();

            // Max lengths for string columns
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .IsRequired();

            // BCrypt hashes are ~60 chars
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(500)
                .IsRequired();
        });
    }
}
