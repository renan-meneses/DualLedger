using Dapper;
using DualLedger.Domain.Entities;
using DualLedger.Domain.Interfaces;
using DualLedger.Infrastructure.Data;

namespace DualLedger.Infrastructure.Repositories;

public sealed class CompanyRepository : ICompanyRepository
{
    private readonly DbSession _session;

    public CompanyRepository(DbSession session)
    {
        _session = session;
    }

    public async Task<Company?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Companies\" WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = id }, _session.Transaction, cancellationToken: ct);
        var row = await _session.Connection.QuerySingleOrDefaultAsync<CompanyRow>(cmd);
        return row is null ? null : MapToEntity(row);
    }

    public async Task<IReadOnlyList<Company>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Companies\" WHERE \"UserId\" = @UserId";
        var cmd = new CommandDefinition(sql, new { UserId = userId }, _session.Transaction, cancellationToken: ct);
        var rows = await _session.Connection.QueryAsync<CompanyRow>(cmd);
        return rows.Select(MapToEntity).ToList();
    }

    public async Task AddAsync(Company company, CancellationToken ct = default)
    {
        var sql = """
            INSERT INTO "Companies" ("Id", "UserId", "RegisteredName", "TaxId")
            VALUES (@Id, @UserId, @RegisteredName, @TaxId)
            """;
        var cmd = new CommandDefinition(sql, new
        {
            company.Id, company.UserId, company.RegisteredName, company.TaxId
        }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    private static Company MapToEntity(CompanyRow row)
    {
        var company = new Company(row.UserId, row.RegisteredName, row.TaxId);
        ReflectionHelper.SetField(company, "Id", row.Id);
        return company;
    }

    private sealed record CompanyRow(Guid Id, Guid UserId, string RegisteredName, string TaxId);
}
