using Microsoft.EntityFrameworkCore;
using ShipmentService.Domain.Entities;

namespace ShipmentService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Package> Packages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Sender Address relation
            modelBuilder.Entity<Shipment>()
                .HasOne(s => s.SenderAddress)
                .WithMany()
                .OnDelete(DeleteBehavior.NoAction);

            // Receiver Address relation
            modelBuilder.Entity<Shipment>()
                .HasOne(s => s.ReceiverAddress)
                .WithMany()
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}