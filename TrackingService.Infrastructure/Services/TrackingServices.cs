using TrackingService.Application.Interfaces;
using TrackingService.Domain.Entities;
using TrackingService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace TrackingService.Infrastructure.Services
{
    public class TrackingServices : ITrackingService
    {
        private readonly AppDbContext _context;

        public TrackingServices(AppDbContext context)
        {
            _context = context;
        }

        // ---------------- TRACKING ----------------
        public async Task<string> AddTrackingEvent(int shipmentId, string status)
        {
            var tracking = new TrackingEvent
            {
                ShipmentId = shipmentId,
                Status = status
            };

            _context.TrackingEvents.Add(tracking);
            await _context.SaveChangesAsync();

            return "Tracking Updated";
        }

        public async Task<List<TrackingEvent>> GetTracking(int shipmentId)
        {
            return await _context.TrackingEvents
                .Where(t => t.ShipmentId == shipmentId)
                .OrderBy(t => t.Timestamp)
                .ToListAsync();
        }

        // ---------------- DOCUMENT ----------------
        public async Task<string> UploadDocument(int shipmentId, string fileName)
        {
            var doc = new Document
            {
                ShipmentId = shipmentId,
                FileName = fileName,
                FilePath = "/uploads/" + fileName
            };

            _context.Documents.Add(doc);
            await _context.SaveChangesAsync();

            return "Document Uploaded";
        }

        // ---------------- DELIVERY PROOF ----------------
        public async Task<DeliveryProof> GetDeliveryProof(int shipmentId)
        {
            return await _context.DeliveryProofs
                .FirstOrDefaultAsync(d => d.ShipmentId == shipmentId);
        }
    }
}