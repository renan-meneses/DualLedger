using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;

namespace DualLedger.Domain.Services;

public sealed class CreditCardEngine
{
    private readonly ICreditCardRepository _creditCardRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreditCardEngine(
        ICreditCardRepository creditCardRepository,
        IInvoiceRepository invoiceRepository,
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _creditCardRepository = creditCardRepository;
        _invoiceRepository = invoiceRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public (int Month, int Year) ResolveInvoicePeriod(int purchaseDay, int closingDay, int currentMonth, int currentYear)
    {
        if (purchaseDay <= closingDay)
        {
            return (currentMonth, currentYear);
        }

        var nextMonth = currentMonth + 1;
        var nextYear = currentYear;
        if (nextMonth > 12)
        {
            nextMonth = 1;
            nextYear++;
        }
        return (nextMonth, nextYear);
    }

    public DateOnly CalculateDueDate(int dueDay, int invoiceMonth, int invoiceYear)
    {
        var daysInMonth = DateTime.DaysInMonth(invoiceYear, invoiceMonth);
        var actualDueDay = Math.Min(dueDay, daysInMonth);
        return new DateOnly(invoiceYear, invoiceMonth, actualDueDay);
    }

    public async Task<Invoice> RoutePurchaseToInvoiceAsync(
        CreditCard card,
        decimal amount,
        string description,
        DateTime purchaseDate,
        int totalInstallments,
        Guid? categoryId = null,
        CancellationToken ct = default)
    {
        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            card.ReserveLimit(amount);

            var (invoiceMonth, invoiceYear) = ResolveInvoicePeriod(
                purchaseDate.Day,
                card.ClosingDay,
                purchaseDate.Month,
                purchaseDate.Year);

            var dueDate = CalculateDueDate(card.DueDay, invoiceMonth, invoiceYear);

            var invoice = await _invoiceRepository.GetOpenInvoiceAsync(card.Id, invoiceMonth, invoiceYear, ct);
            if (invoice is null)
            {
                invoice = new Invoice(card.Id, invoiceMonth, invoiceYear, dueDate);
                await _invoiceRepository.AddAsync(invoice, ct);
            }

            var installmentAmount = Math.Round(amount / totalInstallments, 2);

            for (var i = 1; i <= totalInstallments; i++)
            {
                var (instMonth, instYear) = ResolveInstallmentPeriod(i, invoiceMonth, invoiceYear, card.ClosingDay);

                var instDueDate = CalculateDueDate(card.DueDay, instMonth, instYear);
                var instInvoice = await _invoiceRepository.GetOpenInvoiceAsync(card.Id, instMonth, instYear, ct);
                if (instInvoice is null)
                {
                    instInvoice = new Invoice(card.Id, instMonth, instYear, instDueDate);
                    await _invoiceRepository.AddAsync(instInvoice, ct);
                }

                var isLastInstallment = i == totalInstallments;
                var instAmount = isLastInstallment
                    ? amount - (installmentAmount * (totalInstallments - 1))
                    : installmentAmount;

                var transaction = new Transaction(
                    card.AccountId,
                    instAmount,
                    TransactionType.Debit,
                    purchaseDate,
                    $"{description} ({i}/{totalInstallments})",
                    categoryId,
                    instInvoice.Id,
                    i,
                    totalInstallments);

                await _transactionRepository.AddAsync(transaction, ct);
                instInvoice.AddTransaction(transaction);
                await _invoiceRepository.UpdateTotalAmountAsync(instInvoice.Id, instInvoice.TotalAmount, ct);
            }

            await _creditCardRepository.UpdateLimitAsync(card.Id, card.LimitAvailable, ct);
            await _unitOfWork.CommitAsync(ct);

            return invoice;
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

    private static (int Month, int Year) ResolveInstallmentPeriod(
        int installmentNumber,
        int invoiceMonth,
        int invoiceYear,
        int closingDay)
    {
        if (installmentNumber <= 1)
            return (invoiceMonth, invoiceYear);

        var offset = installmentNumber - 1;
        var targetMonth = invoiceMonth + offset;
        var targetYear = invoiceYear;

        while (targetMonth > 12)
        {
            targetMonth -= 12;
            targetYear++;
        }

        return (targetMonth, targetYear);
    }
}
