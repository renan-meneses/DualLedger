using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using FluentAssertions;

namespace DualLedger.Modules.Finance.Tests.CreditCardEngine;

public class CreditCardEntityTests
{
    [Fact]
    public void ReserveLimit_ShouldReduceAvailableLimit()
    {
        var card = new CreditCard(Guid.NewGuid(), "Test Card", 1000, 15, 10);
        card.ReserveLimit(300);
        card.LimitAvailable.Should().Be(700);
    }

    [Fact]
    public void ReserveLimit_ShouldThrowWhenInsufficientLimit()
    {
        var card = new CreditCard(Guid.NewGuid(), "Test Card", 500, 15, 10);
        var act = () => card.ReserveLimit(600);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ReleaseLimit_ShouldRestoreAvailableLimit()
    {
        var card = new CreditCard(Guid.NewGuid(), "Test Card", 1000, 15, 10);
        card.ReserveLimit(400);
        card.ReleaseLimit(200);
        card.LimitAvailable.Should().Be(800);
    }

    [Fact]
    public void ReleaseLimit_ShouldNotExceedTotalLimit()
    {
        var card = new CreditCard(Guid.NewGuid(), "Test Card", 1000, 15, 10);
        card.ReserveLimit(100);
        card.ReleaseLimit(200);
        card.LimitAvailable.Should().Be(1000);
    }
}

public class InvoiceEntityTests
{
    [Fact]
    public void AddTransaction_ShouldUpdateTotalAmount()
    {
        var invoice = new Invoice(Guid.NewGuid(), 6, 2024, new DateOnly(2024, 7, 10));
        var tx = BuildTransaction(500);
        invoice.AddTransaction(tx);
        invoice.TotalAmount.Should().Be(500);
        invoice.Status.Should().Be(InvoiceStatus.Open);
    }

    [Fact]
    public void Close_ShouldSetStatusToClosed()
    {
        var invoice = new Invoice(Guid.NewGuid(), 6, 2024, new DateOnly(2024, 7, 10));
        invoice.Close();
        invoice.Status.Should().Be(InvoiceStatus.Closed);
    }

    [Fact]
    public void MarkAsPaid_ShouldSetStatusToPaid()
    {
        var invoice = new Invoice(Guid.NewGuid(), 6, 2024, new DateOnly(2024, 7, 10));
        invoice.MarkAsPaid();
        invoice.Status.Should().Be(InvoiceStatus.Paid);
    }

    private static Transaction BuildTransaction(decimal amount)
    {
        return new Transaction(
            Guid.NewGuid(), amount, TransactionType.Debit,
            DateTime.UtcNow, "Test purchase");
    }
}

public class AccountEntityTests
{
    [Fact]
    public void PersonalAccount_HasNoCompanyId()
    {
        var account = new Account(Guid.NewGuid(), "Checking", AccountType.Checking);
        account.IsPersonal.Should().BeTrue();
        account.CompanyId.Should().BeNull();
    }

    [Fact]
    public void CorporateAccount_HasCompanyId()
    {
        var account = new Account(Guid.NewGuid(), "Corporate Checking", AccountType.Checking, Guid.NewGuid());
        account.IsPersonal.Should().BeFalse();
        account.CompanyId.Should().NotBeNull();
    }

    [Fact]
    public void Credit_ShouldIncreaseBalance()
    {
        var account = new Account(Guid.NewGuid(), "Test", AccountType.Checking);
        account.Credit(1000);
        account.Balance.Should().Be(1000);
    }

    [Fact]
    public void Debit_ShouldDecreaseBalance()
    {
        var account = new Account(Guid.NewGuid(), "Test", AccountType.Checking);
        account.Credit(1000);
        account.Debit(400);
        account.Balance.Should().Be(600);
    }
}
