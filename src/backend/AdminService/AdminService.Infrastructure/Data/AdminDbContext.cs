using AdminService.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Infrastructure.Data;

public sealed class AdminDbContext : DbContext
{
    public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options)
    {
    }

    public DbSet<AdminException> AdminExceptions => Set<AdminException>();
    public DbSet<Hub> Hubs => Set<Hub>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<ShipmentDriver> ShipmentDrivers => Set<ShipmentDriver>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure ShipmentDriver entity
        modelBuilder.Entity<ShipmentDriver>()
            .HasKey(sd => sd.Id);

        modelBuilder.Entity<ShipmentDriver>()
            .Property(sd => sd.ShipmentId)
            .IsRequired();

        modelBuilder.Entity<ShipmentDriver>()
            .Property(sd => sd.DriverId)
            .IsRequired();

        modelBuilder.Entity<ShipmentDriver>()
            .HasOne(sd => sd.Driver)
            .WithMany()
            .HasForeignKey(sd => sd.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ShipmentDriver>()
            .HasIndex(sd => new { sd.ShipmentId, sd.Status })
            .HasName("IX_ShipmentDriver_ShipmentId_Status");
    }
}
