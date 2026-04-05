using Microsoft.EntityFrameworkCore;
using TrackingService.Domain.Entities;

namespace TrackingService.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<TrackingEvent> TrackingEvents { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<DeliveryProof> DeliveryProofs { get; set; }
    }
}