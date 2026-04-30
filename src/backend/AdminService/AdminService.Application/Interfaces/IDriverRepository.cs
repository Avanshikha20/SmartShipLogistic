using AdminService.Core.Entities;

namespace AdminService.Application.Interfaces;

public interface IDriverRepository
{
    Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Driver>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Driver> AddAsync(Driver driver, CancellationToken cancellationToken = default);
    Task<Driver> UpdateAsync(Driver driver, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
