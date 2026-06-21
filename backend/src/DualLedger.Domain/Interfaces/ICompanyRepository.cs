using DualLedger.Domain.Entities;

namespace DualLedger.Domain.Interfaces;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Company>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(Company company, CancellationToken ct = default);
}
