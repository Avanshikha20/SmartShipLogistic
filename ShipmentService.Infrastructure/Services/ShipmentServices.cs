using ShipmentService.Application.DTOs;
using ShipmentService.Application.Interfaces;
using ShipmentService.Domain.Entities;
using ShipmentService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Messaging.Publishers;
using Messaging.Events;

namespace ShipmentService.Infrastructure.Services
{
    public class ShipmentServices : IShipmentService
    {
        private readonly AppDbContext _context;
        private readonly IEventPublisher _eventPublisher;

        public ShipmentServices(AppDbContext context, IEventPublisher eventPublisher)
        {
            _context = context;
            _eventPublisher = eventPublisher;
        }

        // ---------------- CREATE ----------------
        public async Task<object> CreateShipment(CreateShipmentDto request, string userEmail)
        {
            var trackingNumber = $"TRK-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";

            var shipment = new Shipment
            {
                UserEmail = userEmail,
                Status = "Created",
                TrackingNumber = trackingNumber,

                SenderAddress = new Address
                {
                    Street = request.SenderAddress.Street,
                    City = request.SenderAddress.City,
                    State = request.SenderAddress.State,
                    ZipCode = request.SenderAddress.ZipCode
                },

                ReceiverAddress = new Address
                {
                    Street = request.ReceiverAddress.Street,
                    City = request.ReceiverAddress.City,
                    State = request.ReceiverAddress.State,
                    ZipCode = request.ReceiverAddress.ZipCode
                },

                Package = new Package
                {
                    Weight = request.Package.Weight,
                    Description = request.Package.Description
                }
            };

            _context.Shipments.Add(shipment);
            await _context.SaveChangesAsync();

            // Publish ShipmentCreated event
            var shipmentCreatedEvent = new ShipmentCreatedEvent
            {
                ShipmentId = shipment.Id,
                UserEmail = userEmail,
                SenderCity = request.SenderAddress.City,
                ReceiverCity = request.ReceiverAddress.City,
                CreatedDate = shipment.CreatedDate,
                Status = "Created",
                TrackingNumber = shipment.TrackingNumber
            };

            await _eventPublisher.PublishAsync(shipmentCreatedEvent, "shipment.created");

            return new { Message = "Shipment Created Successfully", TrackingNumber = trackingNumber };
        }

        // ---------------- GET BY ID ----------------
        public async Task<Shipment> GetShipmentById(int id)
        {
            return await _context.Shipments
                .Include(s => s.SenderAddress)
                .Include(s => s.ReceiverAddress)
                .Include(s => s.Package)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // ---------------- GET MY SHIPMENTS ----------------
        public async Task<List<Shipment>> GetMyShipments(string userEmail)
        {
            return await _context.Shipments
                .Where(s => s.UserEmail == userEmail)
                .Include(s => s.SenderAddress)
                .Include(s => s.ReceiverAddress)
                .Include(s => s.Package)
                .ToListAsync();
        }
        public async Task<List<Shipment>> GetAllShipments()
        {
            return await _context.Shipments
                .Include(s => s.SenderAddress)
                .Include(s => s.ReceiverAddress)
                .Include(s => s.Package)
                .ToListAsync();
        }

        // ---------------- UPDATE STATUS ----------------
        public async Task<Shipment> UpdateShipmentStatus(int id, string status)
        {
            var allowedStatuses = new[] { "Booked", "Shipped", "In Transit", "Out for Delivery", "Delivered", "Cancelled", "Returned" };
            
            // Validate against the allowed list (case-insensitive)
            var matchedStatus = allowedStatuses.FirstOrDefault(s => s.Equals(status, StringComparison.OrdinalIgnoreCase));
            if (matchedStatus == null)
            {
                throw new ArgumentException($"Please use one of these specific statuses: {string.Join(", ", allowedStatuses)}");
            }

            var shipment = await _context.Shipments.FirstOrDefaultAsync(s => s.Id == id);
            if (shipment == null) return null;

            var previousStatus = shipment.Status;
            shipment.Status = matchedStatus; // use perfectly formatted match
            await _context.SaveChangesAsync();

            var statusChangedEvent = new ShipmentStatusChangedEvent
            {
                ShipmentId = shipment.Id,
                PreviousStatus = previousStatus,
                NewStatus = status,
                ChangedDate = DateTime.UtcNow,
                UserEmail = shipment.UserEmail,
                TrackingNumber = shipment.TrackingNumber
            };

            await _eventPublisher.PublishAsync(statusChangedEvent, "shipment.status.changed");

            return shipment;
        }

        // ---------------- SYNC STATUS FROM TRACKING ----------------
        public async Task SyncStatusFromTracking(string trackingNumber, string newStatus)
        {
            var shipment = await _context.Shipments.FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);
            if (shipment != null)
            {
                shipment.Status = newStatus;
                await _context.SaveChangesAsync();
            }
        }
    }
}