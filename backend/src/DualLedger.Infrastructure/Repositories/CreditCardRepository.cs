using Dapper;
using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;
using DualLedger.Infrastructure.Data;

namespace DualLedger.Infrastructure.Repositories;

public sealed class CreditCardRepository : ICreditCardRepository
{
    private readonly DbSession _session;

    public CreditCardRepository(DbSession session)
    {
        _session = session;
    }

    public async Task<CreditCard?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"CreditCards\" WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = id }, _session.Transaction, cancellationToken: ct);
        var row = await _session.Connection.QuerySingleOrDefaultAsync<CreditCardRow>(cmd);
        return row is null ? null : MapToEntity(row);
    }

    public async Task<IReadOnlyList<CreditCard>> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"CreditCards\" WHERE \"AccountId\" = @AccountId";
        var cmd = new CommandDefinition(sql, new { AccountId = accountId }, _session.Transaction, cancellationToken: ct);
        var rows = await _session.Connection.QueryAsync<CreditCardRow>(cmd);
        return rows.Select(MapToEntity).ToList();
    }

    public async Task AddAsync(CreditCard creditCard, CancellationToken ct = default)
    {
        var sql = """
            INSERT INTO "CreditCards" ("Id", "AccountId", "Name", "LimitTotal", "LimitAvailable", "ClosingDay", "DueDay")
            VALUES (@Id, @AccountId, @Name, @LimitTotal, @LimitAvailable, @ClosingDay, @DueDay)
            """;
        var cmd = new CommandDefinition(sql, new
        {
            creditCard.Id, creditCard.AccountId, creditCard.Name,
            creditCard.LimitTotal, creditCard.LimitAvailable,
            creditCard.ClosingDay, creditCard.DueDay
        }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    public async Task UpdateLimitAsync(Guid creditCardId, decimal limitAvailable, CancellationToken ct = default)
    {
        var sql = "UPDATE \"CreditCards\" SET \"LimitAvailable\" = @LimitAvailable WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = creditCardId, LimitAvailable = limitAvailable }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    private static CreditCard MapToEntity(CreditCardRow row)
    {
        var card = new CreditCard(row.AccountId, row.Name, row.LimitTotal, row.ClosingDay, row.DueDay);
        ReflectionHelper.SetField(card, "Id", row.Id);
        ReflectionHelper.SetField(card, "LimitAvailable", row.LimitAvailable);
        return card;
    }

    private sealed record CreditCardRow(Guid Id, Guid AccountId, string Name, decimal LimitTotal, decimal LimitAvailable, int ClosingDay, int DueDay);
}
