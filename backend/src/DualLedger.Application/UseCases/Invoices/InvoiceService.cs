using DualLedger.Application.DTOs;
using DualLedger.Domain.Interfaces;

namespace DualLedger.Application.UseCases.Invoices;

public sealed class InvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ITransactionRepository _transactionRepository;

    public InvoiceService(IInvoiceRepository invoiceRepository, ITransactionRepository transactionRepository)
    {
        _invoiceRepository = invoiceRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<IReadOnlyList<InvoiceDto>> GetByCreditCardAsync(Guid creditCardId, CancellationToken ct = default)
    {
        var invoices = await _invoiceRepository.GetByCreditCardIdAsync(creditCardId, ct);
        return invoices.Select(i => new InvoiceDto(
            i.Id, i.CreditCardId, i.MonthReference, i.YearReference,
            i.DueDate, i.Status.ToString(), i.TotalAmount)).ToList();
    }

    public async Task<IReadOnlyList<TransactionDto>> GetInvoiceTransactionsAsync(Guid invoiceId, CancellationToken ct = default)
    {
        var transactions = await _transactionRepository.GetByInvoiceIdAsync(invoiceId, ct);
        return transactions.Select(t => new TransactionDto(
            t.Id, t.AccountId, t.InvoiceId, t.CategoryId, t.Amount,
            t.Type.ToString(), t.CompetenceDate, t.PaymentDate,
            t.Status.ToString(), t.CurrentInstallment, t.TotalInstallments,
            t.Description)).ToList();
    }
}
