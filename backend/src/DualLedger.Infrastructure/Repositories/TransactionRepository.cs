using Dapper;
using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;
using DualLedger.Infrastructure.Data;

namespace DualLedger.Infrastructure.Repositories;

public sealed class TransactionRepository : ITransactionRepository
{
    private readonly DbSession _session;

    public TransactionRepository(DbSession session)
    {
        _session = session;
    }

    public async Task<Transaction?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Transactions\" WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = id }, _session.Transaction, cancellationToken: ct);
        var row = await _session.Connection.QuerySingleOrDefaultAsync<TransactionRow>(cmd);
        return row is null ? null : MapToEntity(row);
    }

    public async Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, int page, int pageSize, CancellationToken ct = default)
    {
        var offset = (page - 1) * pageSize;
        var sql = """
            SELECT * FROM "Transactions"
            WHERE "AccountId" = @AccountId
            ORDER BY "CompetenceDate" DESC
            LIMIT @Limit OFFSET @Offset
            """;
        var cmd = new CommandDefinition(sql, new { AccountId = accountId, Limit = pageSize, Offset = offset }, _session.Transaction, cancellationToken: ct);
        var rows = await _session.Connection.QueryAsync<TransactionRow>(cmd);
        return rows.Select(MapToEntity).ToList();
    }

    public async Task<IReadOnlyList<Transaction>> GetByInvoiceIdAsync(Guid invoiceId, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Transactions\" WHERE \"InvoiceId\" = @InvoiceId ORDER BY \"CurrentInstallment\"";
        var cmd = new CommandDefinition(sql, new { InvoiceId = invoiceId }, _session.Transaction, cancellationToken: ct);
        var rows = await _session.Connection.QueryAsync<TransactionRow>(cmd);
        return rows.Select(MapToEntity).ToList();
    }

    public async Task AddAsync(Transaction transaction, CancellationToken ct = default)
    {
        var sql = """
            INSERT INTO "Transactions" (
                "Id", "AccountId", "InvoiceId", "CategoryId", "Amount",
                "Type", "CompetenceDate", "PaymentDate", "Status",
                "CurrentInstallment", "TotalInstallments", "Description",
                "RelatedTransactionId")
            VALUES (
                @Id, @AccountId, @InvoiceId, @CategoryId, @Amount,
                @Type, @CompetenceDate, @PaymentDate, @Status,
                @CurrentInstallment, @TotalInstallments, @Description,
                @RelatedTransactionId)
            """;
        var cmd = new CommandDefinition(sql, new
        {
            transaction.Id, transaction.AccountId, transaction.InvoiceId,
            transaction.CategoryId, transaction.Amount,
            Type = transaction.Type.ToString(), transaction.CompetenceDate,
            transaction.PaymentDate, Status = transaction.Status.ToString(),
            transaction.CurrentInstallment, transaction.TotalInstallments,
            transaction.Description, transaction.RelatedTransactionId
        }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    public async Task UpdateStatusAsync(Guid transactionId, string status, CancellationToken ct = default)
    {
        var sql = "UPDATE \"Transactions\" SET \"Status\" = @Status WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = transactionId, Status = status }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    private static Transaction MapToEntity(TransactionRow row)
    {
        var type = Enum.Parse<TransactionType>(row.Type);
        var status = Enum.Parse<TransactionStatus>(row.Status);
        var t = new Transaction(
            row.AccountId, row.Amount, type, row.CompetenceDate,
            row.Description, row.CategoryId, row.InvoiceId,
            row.CurrentInstallment, row.TotalInstallments, row.RelatedTransactionId);
        ReflectionHelper.SetField(t, "Id", row.Id);
        ReflectionHelper.SetField(t, "PaymentDate", row.PaymentDate);
        ReflectionHelper.SetField(t, "Status", status);
        return t;
    }

    private sealed record TransactionRow(
        Guid Id, Guid AccountId, Guid? InvoiceId, Guid? CategoryId,
        decimal Amount, string Type, DateTime CompetenceDate,
        DateTime? PaymentDate, string Status, int CurrentInstallment,
        int TotalInstallments, string Description, Guid? RelatedTransactionId);
}
