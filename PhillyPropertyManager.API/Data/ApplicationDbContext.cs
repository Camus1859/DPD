using Microsoft.EntityFrameworkCore;
using PhillyPropertyManager.API.Models;

namespace PhillyPropertyManager.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Permit> Permits => Set<Permit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasIndex(p => p.ParcelId).IsUnique();
            entity.Property(p => p.ParcelId).HasMaxLength(20);
            entity.Property(p => p.Address).HasMaxLength(200);
            entity.Property(p => p.City).HasMaxLength(50).HasDefaultValue("Philadelphia");
            entity.Property(p => p.State).HasMaxLength(2).HasDefaultValue("PA");
            entity.Property(p => p.ZipCode).HasMaxLength(10);
            entity.Property(p => p.ZoningDistrict).HasMaxLength(20);
            entity.Property(p => p.OwnerName).HasMaxLength(100);
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(p => p.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<Permit>(entity =>
        {
            entity.HasIndex(p => p.PermitNumber).IsUnique();
            entity.Property(p => p.PermitNumber).HasMaxLength(20);
            entity.Property(p => p.PermitType).HasMaxLength(20);
            entity.Property(p => p.Description).HasMaxLength(500);
            entity.Property(p => p.Status).HasMaxLength(20);
            entity.Property(p => p.ApplicantName).HasMaxLength(100);
            entity.Property(p => p.EstimatedCost).HasColumnType("decimal(18,2)");
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(p => p.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(p => p.Property)
                  .WithMany(pr => pr.Permits)
                  .HasForeignKey(p => p.PropertyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
