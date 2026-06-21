using DualLedger.Domain.Entities;

namespace DualLedger.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task UpdateThemeAsync(Guid userId, string theme, CancellationToken ct = default);
}
