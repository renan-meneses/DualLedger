using DualLedger.Application.DTOs;
using DualLedger.Domain.Services;
using DualLedger.Domain.Interfaces;

namespace DualLedger.Application.UseCases.CreditCards;

public sealed class CreditCardService
{
    private readonly ICreditCardRepository _creditCardRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly CreditCardEngine _engine;

    public CreditCardService(
        ICreditCardRepository creditCardRepository,
        IAccountRepository accountRepository,
        CreditCardEngine engine)
    {
        _creditCardRepository = creditCardRepository;
        _accountRepository = accountRepository;
        _engine = engine;
    }

    public async Task<CreditCardDto> CreateAsync(
        Guid accountId, string name, decimal limitTotal,
        int closingDay, int dueDay, CancellationToken ct = default)
    {
        var account = await _accountRepository.GetByIdAsync(accountId, ct)
            ?? throw new InvalidOperationException("Account not found.");

        var card = new Domain.Entities.CreditCard(accountId, name, limitTotal, closingDay, dueDay);
        await _creditCardRepository.AddAsync(card, ct);

        return MapToDto(card);
    }

    public async Task<IReadOnlyList<CreditCardDto>> GetByAccountAsync(Guid accountId, CancellationToken ct = default)
    {
        var cards = await _creditCardRepository.GetByAccountIdAsync(accountId, ct);
        return cards.Select(MapToDto).ToList();
    }

    public async Task<InvoiceDto> ProcessPurchaseAsync(
        CreditCardPurchaseRequest request, CancellationToken ct = default)
    {
        var card = await _creditCardRepository.GetByIdAsync(request.CreditCardId, ct)
            ?? throw new InvalidOperationException("Credit card not found.");

        var invoice = await _engine.RoutePurchaseToInvoiceAsync(
            card, request.Amount, request.Description,
            request.PurchaseDate, request.TotalInstallments,
            request.CategoryId, ct);

        return new InvoiceDto(
            invoice.Id, invoice.CreditCardId, invoice.MonthReference,
            invoice.YearReference, invoice.DueDate, invoice.Status.ToString(),
            invoice.TotalAmount);
    }

    private static CreditCardDto MapToDto(Domain.Entities.CreditCard c) =>
        new(c.Id, c.AccountId, c.Name, c.LimitTotal, c.LimitAvailable, c.ClosingDay, c.DueDay);
}
