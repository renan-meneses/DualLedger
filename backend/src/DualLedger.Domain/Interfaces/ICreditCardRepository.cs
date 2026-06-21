using DualLedger.Domain.Entities;

namespace DualLedger.Domain.Interfaces;

public interface ICreditCardRepository
{
    Task<CreditCard?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<CreditCard>> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default);
    Task AddAsync(CreditCard creditCard, CancellationToken ct = default);
    Task UpdateLimitAsync(Guid creditCardId, decimal limitAvailable, CancellationToken ct = default);
}
