using DualLedger.Domain.Interfaces;
using Npgsql;

namespace DualLedger.Infrastructure.Data;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly DbSession _session;

    public UnitOfWork(DbSession session)
    {
        _session = session;
    }

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        var conn = (NpgsqlConnection)_session.Connection;
        _session.Transaction = await conn.BeginTransactionAsync(ct);
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_session.Transaction is NpgsqlTransaction tx)
            await tx.CommitAsync(ct);
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_session.Transaction is NpgsqlTransaction tx)
            await tx.RollbackAsync(ct);
    }
}
