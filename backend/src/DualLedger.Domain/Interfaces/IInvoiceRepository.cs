using DualLedger.Domain.Entities;

namespace DualLedger.Domain.Interfaces;

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Invoice?> GetOpenInvoiceAsync(Guid creditCardId, int month, int year, CancellationToken ct = default);
    Task<IReadOnlyList<Invoice>> GetByCreditCardIdAsync(Guid creditCardId, CancellationToken ct = default);
    Task AddAsync(Invoice invoice, CancellationToken ct = default);
    Task UpdateStatusAsync(Guid invoiceId, string status, CancellationToken ct = default);
    Task UpdateTotalAmountAsync(Guid invoiceId, decimal totalAmount, CancellationToken ct = default);
}
