using Dapper;
using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;
using DualLedger.Infrastructure.Data;

namespace DualLedger.Infrastructure.Repositories;

public sealed class InvoiceRepository : IInvoiceRepository
{
    private readonly DbSession _session;

    public InvoiceRepository(DbSession session)
    {
        _session = session;
    }

    public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Invoices\" WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = id }, _session.Transaction, cancellationToken: ct);
        var row = await _session.Connection.QuerySingleOrDefaultAsync<InvoiceRow>(cmd);
        return row is null ? null : MapToEntity(row);
    }

    public async Task<Invoice?> GetOpenInvoiceAsync(Guid creditCardId, int month, int year, CancellationToken ct = default)
    {
        var sql = """
            SELECT * FROM "Invoices"
            WHERE "CreditCardId" = @CreditCardId
              AND "MonthReference" = @Month
              AND "YearReference" = @Year
              AND "Status" = 'Open'
            LIMIT 1
            """;
        var cmd = new CommandDefinition(sql, new { CreditCardId = creditCardId, Month = month, Year = year }, _session.Transaction, cancellationToken: ct);
        var row = await _session.Connection.QuerySingleOrDefaultAsync<InvoiceRow>(cmd);
        return row is null ? null : MapToEntity(row);
    }

    public async Task<IReadOnlyList<Invoice>> GetByCreditCardIdAsync(Guid creditCardId, CancellationToken ct = default)
    {
        var sql = "SELECT * FROM \"Invoices\" WHERE \"CreditCardId\" = @CreditCardId ORDER BY \"YearReference\" DESC, \"MonthReference\" DESC";
        var cmd = new CommandDefinition(sql, new { CreditCardId = creditCardId }, _session.Transaction, cancellationToken: ct);
        var rows = await _session.Connection.QueryAsync<InvoiceRow>(cmd);
        return rows.Select(MapToEntity).ToList();
    }

    public async Task AddAsync(Invoice invoice, CancellationToken ct = default)
    {
        var sql = """
            INSERT INTO "Invoices" ("Id", "CreditCardId", "MonthReference", "YearReference", "DueDate", "Status", "TotalAmount")
            VALUES (@Id, @CreditCardId, @MonthReference, @YearReference, @DueDate, @Status, @TotalAmount)
            """;
        var cmd = new CommandDefinition(sql, new
        {
            invoice.Id, invoice.CreditCardId, invoice.MonthReference,
            invoice.YearReference, invoice.DueDate,
            Status = invoice.Status.ToString(), invoice.TotalAmount
        }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    public async Task UpdateStatusAsync(Guid invoiceId, string status, CancellationToken ct = default)
    {
        var sql = "UPDATE \"Invoices\" SET \"Status\" = @Status WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = invoiceId, Status = status }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    public async Task UpdateTotalAmountAsync(Guid invoiceId, decimal totalAmount, CancellationToken ct = default)
    {
        var sql = "UPDATE \"Invoices\" SET \"TotalAmount\" = @TotalAmount WHERE \"Id\" = @Id";
        var cmd = new CommandDefinition(sql, new { Id = invoiceId, TotalAmount = totalAmount }, _session.Transaction, cancellationToken: ct);
        await _session.Connection.ExecuteAsync(cmd);
    }

    private static Invoice MapToEntity(InvoiceRow row)
    {
        var invoice = new Invoice(row.CreditCardId, row.MonthReference, row.YearReference, row.DueDate);
        ReflectionHelper.SetField(invoice, "Id", row.Id);
        ReflectionHelper.SetField(invoice, "Status", Enum.Parse<InvoiceStatus>(row.Status));
        ReflectionHelper.SetField(invoice, "TotalAmount", row.TotalAmount);
        return invoice;
    }

    private sealed record InvoiceRow(Guid Id, Guid CreditCardId, int MonthReference, int YearReference, DateOnly DueDate, string Status, decimal TotalAmount);
}
