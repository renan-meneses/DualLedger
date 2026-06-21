using Dapper;
using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;
using DualLedger.Infrastructure.Data;

namespace DualLedger.Infrastructure.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private readonly DbSession _session;

    public AccountRepository(DbSession session)
    {
        _session = session;
    }

    public async Task<Account?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Accounts\" WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = id }, _session.Transaction, cancellationToken: ct);
        var row = await _session.Connection.QuerySingleOrDefaultAsync<AccountRow>(cmd);
        return row is null ? null : MapToEntity(row);
    }

    public async Task<IReadOnlyList<Account>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Accounts\" WHERE \"UserId\" = @UserId";
        var cmd = new CommandDefinition(sql, new { UserId = userId }, _session.Transaction, cancellationToken: ct);
        var rows = await _session.Connection.QueryAsync<AccountRow>(cmd);
        return rows.Select(MapToEntity).ToList();
    }

    public async Task<IReadOnlyList<Account>> GetByCompanyIdAsync(Guid companyId, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Accounts\" WHERE \"CompanyId\" = @CompanyId";
        var cmd = new CommandDefinition(sql, new { CompanyId = companyId }, _session.Transaction, cancellationToken: ct);
        var rows = await _session.Connection.QueryAsync<AccountRow>(cmd);
        return rows.Select(MapToEntity).ToList();
    }

    public async Task AddAsync(Account account, CancellationToken ct = default)
    {
        var sql = """
            INSERT INTO "Accounts" ("Id", "UserId", "CompanyId", "Name", "Type", "Balance")
            VALUES (@Id, @UserId, @CompanyId, @Name, @Type, @Balance)
            """;
        var cmd = new CommandDefinition(sql, new
        {
            account.Id, account.UserId, CompanyId = account.CompanyId,
            account.Name, Type = account.Type.ToString(), account.Balance
        }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    public async Task UpdateBalanceAsync(Guid accountId, decimal balance, CancellationToken ct = default)
    {
        var sql = "UPDATE \"Accounts\" SET \"Balance\" = @Balance WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = accountId, Balance = balance }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    private static Account MapToEntity(AccountRow row)
    {
        var account = new Account(row.UserId, row.Name, Enum.Parse<AccountType>(row.Type), row.CompanyId);
        ReflectionHelper.SetField(account, "Id", row.Id);
        ReflectionHelper.SetField(account, "Balance", row.Balance);
        return account;
    }

    private sealed record AccountRow(Guid Id, Guid UserId, Guid? CompanyId, string Name, string Type, decimal Balance);
}
