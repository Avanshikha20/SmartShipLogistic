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
        public async Task<string> AddTrackingEvent(string trackingNumber, string status)
        {
            if (status.Equals("Delivered", StringComparison.OrdinalIgnoreCase))
            {
                var hasProof = await _context.DeliveryProofs.AnyAsync(d => d.TrackingNumber == trackingNumber);
                if (!hasProof) throw new Exception("Cannot set status to Delivered without an uploaded Proof of Delivery.");
            }

            await SaveTrackingEventToDb(trackingNumber, status);

            return "Tracking Updated";
        }

        // Used internally by RabbitMQ consumers — skips publishing to avoid circular chains
        public async Task<string> AddTrackingEventInternal(string trackingNumber, string status)
        {
            await SaveTrackingEventToDb(trackingNumber, status);
            return "Tracking Updated";
        }

        private async Task SaveTrackingEventToDb(string trackingNumber, string status)
        {
            var tracking = new TrackingEvent
            {
                TrackingNumber = trackingNumber,
                Status = status
            };
            _context.TrackingEvents.Add(tracking);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TrackingEvent>> GetTracking(string trackingNumber)
        {
            return await _context.TrackingEvents
                .Where(t => t.TrackingNumber == trackingNumber)
                .OrderBy(t => t.Timestamp)
                .ToListAsync();
        }

        // ---------------- DOCUMENT ----------------
        public async Task<string> UploadDocument(string trackingNumber, string fileName)
        {
            var doc = new Document
            {
                TrackingNumber = trackingNumber,
                FileName = fileName,
                FilePath = "/uploads/" + fileName
            };

            _context.Documents.Add(doc);
            await _context.SaveChangesAsync();

            return "Document Uploaded";
        }

        // ---------------- DELIVERY PROOF ----------------
        public async Task<DeliveryProof> GetDeliveryProof(string trackingNumber)
        {
            return await _context.DeliveryProofs
                .FirstOrDefaultAsync(d => d.TrackingNumber == trackingNumber);
        }

        public async Task<string> UploadDeliveryProof(string trackingNumber, string proofImagePath)
        {
            var proof = new DeliveryProof
            {
                TrackingNumber = trackingNumber,
                ProofImagePath = proofImagePath
            };
            _context.DeliveryProofs.Add(proof);
            await _context.SaveChangesAsync();

            // Enforce Delivered state immediately
            return await AddTrackingEvent(trackingNumber, "Delivered");
        }
    }
}