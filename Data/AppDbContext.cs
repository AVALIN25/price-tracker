using Microsoft.EntityFrameworkCore;
using PriceTracker.Models;

namespace PriceTracker.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options)
      : base(options)
  {
  }

  public DbSet<ApartmentSubscription> ApartmentSubscriptions => Set<ApartmentSubscription>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<ApartmentSubscription>(entity =>
    {
      entity.HasKey(x => x.Id);

      entity.Property(x => x.ApartmentUrl)
          .IsRequired()
          .HasMaxLength(1000);

      entity.Property(x => x.Email)
          .IsRequired()
          .HasMaxLength(320);

      entity.HasIndex(x => new { x.ApartmentUrl, x.Email })
          .IsUnique();
    });
  }
}
