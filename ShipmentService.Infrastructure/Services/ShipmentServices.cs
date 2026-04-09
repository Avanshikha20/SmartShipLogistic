using ShipmentService.Application.DTOs;
using ShipmentService.Application.Interfaces;
using ShipmentService.Domain.Entities;
using ShipmentService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ShipmentService.Infrastructure.Services
{
    public class ShipmentServices : IShipmentService
    {
        private readonly AppDbContext _context;

        public ShipmentServices(AppDbContext context)
        {
            _context = context;
        }

        // ---------------- CREATE ----------------
        public async Task<string> CreateShipment(CreateShipmentDto request, string userEmail)
        {
            var shipment = new Shipment
            {
                UserEmail = userEmail,
                Status = "Created",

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

            return "Shipment Created Successfully";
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
    }
}