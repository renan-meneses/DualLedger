using DualLedger.Domain.Interfaces;
using DualLedger.Domain.Services;
using FluentAssertions;
using NSubstitute;

namespace DualLedger.Modules.Finance.Tests.CreditCardEngine;

public class CreditCardEngineTests
{
    private readonly Domain.Services.CreditCardEngine _engine;

    public CreditCardEngineTests()
    {
        var cardRepo = Substitute.For<ICreditCardRepository>();
        var invoiceRepo = Substitute.For<IInvoiceRepository>();
        var txRepo = Substitute.For<ITransactionRepository>();
        var uow = Substitute.For<IUnitOfWork>();
        _engine = new Domain.Services.CreditCardEngine(cardRepo, invoiceRepo, txRepo, uow);
    }

    [Theory]
    [InlineData(5, 15, 6, 2024, 6, 2024)]
    [InlineData(15, 15, 6, 2024, 6, 2024)]
    [InlineData(20, 15, 8, 2024, 7, 2024)]
    [InlineData(31, 15, 2, 2025, 1, 2025)]
    public void ResolveInvoicePeriod_ShouldRouteToCorrectMonth(int purchaseDay, int closingDay, int expectedMonth, int expectedYear, int currentMonth, int currentYear)
    {
        var (month, year) = _engine.ResolveInvoicePeriod(purchaseDay, closingDay, currentMonth, currentYear);
        month.Should().Be(expectedMonth);
        year.Should().Be(expectedYear);
    }

    [Theory]
    [InlineData(1, 6, 2024, 6, 1, 2024)]
    [InlineData(31, 1, 2024, 1, 31, 2024)]
    [InlineData(31, 2, 2024, 2, 29, 2024)]
    [InlineData(31, 2, 2023, 2, 28, 2023)]
    [InlineData(31, 4, 2024, 4, 30, 2024)]
    public void CalculateDueDate_ShouldClampToMonthEnd(int dueDay, int month, int year, int expectedMonth, int expectedDay, int expectedYear)
    {
        var date = _engine.CalculateDueDate(dueDay, month, year);
        date.Month.Should().Be(expectedMonth);
        date.Day.Should().Be(expectedDay);
        date.Year.Should().Be(expectedYear);
    }
}
