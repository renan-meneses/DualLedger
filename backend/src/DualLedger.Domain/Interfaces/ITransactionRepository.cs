using DualLedger.Domain.Entities;

namespace DualLedger.Domain.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, int page, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<Transaction>> GetByInvoiceIdAsync(Guid invoiceId, CancellationToken ct = default);
    Task AddAsync(Transaction transaction, CancellationToken ct = default);
    Task UpdateStatusAsync(Guid transactionId, string status, CancellationToken ct = default);
}
