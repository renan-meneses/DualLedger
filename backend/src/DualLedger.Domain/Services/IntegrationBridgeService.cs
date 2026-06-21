using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;

namespace DualLedger.Domain.Services;

public sealed class IntegrationBridgeService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public IntegrationBridgeService(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<(Transaction Outflow, Transaction Inflow)> ExecuteProLaboreAsync(
        Guid corporateAccountId,
        Guid personalAccountId,
        decimal amount,
        string description,
        DateTime competenceDate,
        CancellationToken ct = default)
    {
        return await ExecuteBridgeAsync(corporateAccountId, personalAccountId, amount, description, competenceDate, BridgeOperationType.ProLabore, ct);
    }

    public async Task<(Transaction Outflow, Transaction Inflow)> ExecuteCapitalInjectionAsync(
        Guid personalAccountId,
        Guid corporateAccountId,
        decimal amount,
        string description,
        DateTime competenceDate,
        CancellationToken ct = default)
    {
        return await ExecuteBridgeAsync(personalAccountId, corporateAccountId, amount, description, competenceDate, BridgeOperationType.CapitalInjection, ct);
    }

    private async Task<(Transaction Outflow, Transaction Inflow)> ExecuteBridgeAsync(
        Guid sourceAccountId,
        Guid targetAccountId,
        decimal amount,
        string description,
        DateTime competenceDate,
        BridgeOperationType operationType,
        CancellationToken ct = default)
    {
        var sourceAccount = await _accountRepository.GetByIdAsync(sourceAccountId, ct)
            ?? throw new InvalidOperationException("Source account not found.");

        var targetAccount = await _accountRepository.GetByIdAsync(targetAccountId, ct)
            ?? throw new InvalidOperationException("Target account not found.");

        ValidateBridgeIsolation(sourceAccount, targetAccount, operationType);

        await _unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var outflowDescription = $"[{operationType}] Outflow: {description}";
            var inflowDescription = $"[{operationType}] Inflow: {description}";

            var outflow = new Transaction(
                sourceAccountId, amount, TransactionType.Debit,
                competenceDate, outflowDescription);

            var inflow = new Transaction(
                targetAccountId, amount, TransactionType.Credit,
                competenceDate, inflowDescription,
                relatedTransactionId: outflow.Id);

            await _transactionRepository.AddAsync(outflow, ct);
            await _transactionRepository.AddAsync(inflow, ct);

            sourceAccount.Debit(amount);
            targetAccount.Credit(amount);

            await _accountRepository.UpdateBalanceAsync(sourceAccountId, sourceAccount.Balance, ct);
            await _accountRepository.UpdateBalanceAsync(targetAccountId, targetAccount.Balance, ct);

            await _unitOfWork.CommitAsync(ct);

            return (outflow, inflow);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(ct);
            throw;
        }
    }

    private static void ValidateBridgeIsolation(Account source, Account target, BridgeOperationType operationType)
    {
        if (source.IsPersonal && target.IsPersonal)
            throw new InvalidOperationException("Bridge operations require accounts from different profiles.");

        if (!source.IsPersonal && !target.IsPersonal)
            throw new InvalidOperationException("Bridge operations require accounts from different profiles.");

        if (operationType is BridgeOperationType.CapitalInjection)
        {
            if (!source.IsPersonal || target.IsPersonal)
                throw new InvalidOperationException("Capital injection must flow from Personal to Corporate.");
        }

        if (operationType is BridgeOperationType.ProLabore or BridgeOperationType.Dividend)
        {
            if (source.IsPersonal || !target.IsPersonal)
                throw new InvalidOperationException("Pró-labore/Dividend must flow from Corporate to Personal.");
        }
    }
}
