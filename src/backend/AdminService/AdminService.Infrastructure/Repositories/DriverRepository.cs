using AdminService.Application.Interfaces;
using AdminService.Core.Entities;
using AdminService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Infrastructure.Repositories;

public class DriverRepository : IDriverRepository
{
    private readonly AdminDbContext _context;

    public DriverRepository(AdminDbContext context)
    {
        _context = context;
    }

    public async Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Drivers.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<List<Driver>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Drivers.ToListAsync(cancellationToken);
    }

    public async Task<Driver> AddAsync(Driver driver, CancellationToken cancellationToken = default)
    {
        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync(cancellationToken);
        return driver;
    }

    public async Task<Driver> UpdateAsync(Driver driver, CancellationToken cancellationToken = default)
    {
        _context.Drivers.Update(driver);
        await _context.SaveChangesAsync(cancellationToken);
        return driver;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var driver = await GetByIdAsync(id, cancellationToken);
        if (driver == null)
            return false;

        _context.Drivers.Remove(driver);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
