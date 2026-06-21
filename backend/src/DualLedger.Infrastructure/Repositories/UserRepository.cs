using Dapper;
using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;
using DualLedger.Infrastructure.Data;

namespace DualLedger.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly DbSession _session;

    public UserRepository(DbSession session)
    {
        _session = session;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Users\" WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = id }, _session.Transaction, cancellationToken: ct);
        var row = await _session.Connection.QuerySingleOrDefaultAsync<UserRow>(cmd);
        return row is null ? null : MapToEntity(row);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Users\" WHERE \"Email\" = @Email";
        var cmd = new CommandDefinition(sql, new { Email = email }, _session.Transaction, cancellationToken: ct);
        var row = await _session.Connection.QuerySingleOrDefaultAsync<UserRow>(cmd);
        return row is null ? null : MapToEntity(row);
    }

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        var sql = """
            INSERT INTO "Users" ("Id", "Name", "Email", "PasswordHash", "ThemePreference")
            VALUES (@Id, @Name, @Email, @PasswordHash, @ThemePreference)
            """;
        var cmd = new CommandDefinition(sql, new
        {
            user.Id,
            user.Name,
            user.Email,
            user.PasswordHash,
            ThemePreference = user.ThemePreference.ToString().ToLower()
        }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    public async Task UpdateThemeAsync(Guid userId, string theme, CancellationToken ct = default)
    {
        var sql = "UPDATE \"Users\" SET \"ThemePreference\" = @Theme WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = userId, Theme = theme }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    private static User MapToEntity(UserRow row)
    {
        var user = new User(row.Name, row.Email, row.PasswordHash);
        ReflectionHelper.SetField(user, "Id", row.Id);
        user.SetThemePreference(Enum.Parse<ThemePreference>(row.ThemePreference, ignoreCase: true));
        return user;
    }

    private sealed record UserRow(Guid Id, string Name, string Email, string PasswordHash, string ThemePreference);
}
