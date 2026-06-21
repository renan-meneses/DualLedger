using DualLedger.Application.DTOs;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;
using DualLedger.Domain.Services;

namespace DualLedger.Application.UseCases.Transactions;

public sealed class TransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IntegrationBridgeService _bridgeService;
    private readonly IUnitOfWork _unitOfWork;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        IntegrationBridgeService bridgeService,
        IUnitOfWork unitOfWork)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _bridgeService = bridgeService;
        _unitOfWork = unitOfWork;
    }

    public async Task<TransactionDto> CreateAsync(
        CreateTransactionRequest request, CancellationToken ct = default)
    {
        var account = await _accountRepository.GetByIdAsync(request.AccountId, ct)
            ?? throw new InvalidOperationException("Account not found.");

        var type = Enum.Parse<TransactionType>(request.Type);
        var transaction = new Domain.Entities.Transaction(
            request.AccountId, request.Amount, type,
            request.CompetenceDate, request.Description,
            request.CategoryId, totalInstallments: request.TotalInstallments);

        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            await _transactionRepository.AddAsync(transaction, ct);

            if (type is TransactionType.Credit)
                account.Credit(request.Amount);
            else
                account.Debit(request.Amount);

            await _accountRepository.UpdateBalanceAsync(account.Id, account.Balance, ct);
            await _unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }

        return MapToDto(transaction);
    }

    public async Task<(TransactionDto Outflow, TransactionDto Inflow)> ExecuteBridgeAsync(
        BridgeOperationRequest request, CancellationToken ct = default)
    {
        var (outflow, inflow) = request.OperationType switch
        {
            "ProLabore" or "Dividend" => await _bridgeService.ExecuteProLaboreAsync(
                request.SourceAccountId, request.TargetAccountId,
                request.Amount, request.Description, request.CompetenceDate, ct),

            "CapitalInjection" => await _bridgeService.ExecuteCapitalInjectionAsync(
                request.SourceAccountId, request.TargetAccountId,
                request.Amount, request.Description, request.CompetenceDate, ct),

            _ => throw new InvalidOperationException("Invalid bridge operation type.")
        };

        return (MapToDto(outflow), MapToDto(inflow));
    }

    public async Task<PaginatedResult<TransactionDto>> GetByAccountAsync(
        Guid accountId, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var transactions = await _transactionRepository.GetByAccountIdAsync(accountId, page, pageSize, ct);
        var items = transactions.Select(MapToDto).ToList();
        return new PaginatedResult<TransactionDto>(items, items.Count, page, pageSize);
    }

    private static TransactionDto MapToDto(Domain.Entities.Transaction t) =>
        new(t.Id, t.AccountId, t.InvoiceId, t.CategoryId, t.Amount, t.Type.ToString(),
            t.CompetenceDate, t.PaymentDate, t.Status.ToString(), t.CurrentInstallment,
            t.TotalInstallments, t.Description);
}
