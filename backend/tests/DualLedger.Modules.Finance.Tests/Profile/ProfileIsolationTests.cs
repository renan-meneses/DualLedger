using DualLedger.Domain.Entities;
using DualLedger.Domain.Enums;
using DualLedger.Domain.Interfaces;
using DualLedger.Domain.Services;
using FluentAssertions;
using NSubstitute;

namespace DualLedger.Modules.Finance.Tests.Profile;

public class ProfileIsolationTests
{
    private readonly IntegrationBridgeService _bridge;
    private readonly IAccountRepository _accountRepo;
    private readonly ITransactionRepository _transactionRepo;
    private readonly IUnitOfWork _uow;

    public ProfileIsolationTests()
    {
        _accountRepo = Substitute.For<IAccountRepository>();
        _transactionRepo = Substitute.For<ITransactionRepository>();
        _uow = Substitute.For<IUnitOfWork>();
        _bridge = new IntegrationBridgeService(_accountRepo, _transactionRepo, _uow);
    }

    [Fact]
    public async Task ProLabore_FromCorporateToPersonal_ShouldSucceed()
    {
        var corporateAccount = new Account(Guid.NewGuid(), "Corporate", AccountType.Checking, Guid.NewGuid());
        var personalAccount = new Account(Guid.NewGuid(), "Personal", AccountType.Checking);
        corporateAccount.Credit(10000);
        personalAccount.Credit(5000);

        _accountRepo.GetByIdAsync(corporateAccount.Id, default).Returns(corporateAccount);
        _accountRepo.GetByIdAsync(personalAccount.Id, default).Returns(personalAccount);

        var (outflow, inflow) = await _bridge.ExecuteProLaboreAsync(
            corporateAccount.Id, personalAccount.Id, 3000, "Pró-labore June", DateTime.UtcNow);

        outflow.Type.Should().Be(TransactionType.Debit);
        outflow.AccountId.Should().Be(corporateAccount.Id);
        inflow.Type.Should().Be(TransactionType.Credit);
        inflow.AccountId.Should().Be(personalAccount.Id);
        inflow.RelatedTransactionId.Should().Be(outflow.Id);
    }

    [Fact]
    public async Task CapitalInjection_FromPersonalToCorporate_ShouldSucceed()
    {
        var personalAccount = new Account(Guid.NewGuid(), "Personal", AccountType.Checking);
        var corporateAccount = new Account(Guid.NewGuid(), "Corporate", AccountType.Checking, Guid.NewGuid());
        personalAccount.Credit(50000);
        corporateAccount.Credit(1000);

        _accountRepo.GetByIdAsync(personalAccount.Id, default).Returns(personalAccount);
        _accountRepo.GetByIdAsync(corporateAccount.Id, default).Returns(corporateAccount);

        var (outflow, inflow) = await _bridge.ExecuteCapitalInjectionAsync(
            personalAccount.Id, corporateAccount.Id, 20000, "Aporte initial", DateTime.UtcNow);

        outflow.Type.Should().Be(TransactionType.Debit);
        outflow.AccountId.Should().Be(personalAccount.Id);
        inflow.Type.Should().Be(TransactionType.Credit);
        inflow.AccountId.Should().Be(corporateAccount.Id);
    }

    [Fact]
    public async Task Bridge_WhenBothPersonal_ShouldThrow()
    {
        var personal1 = new Account(Guid.NewGuid(), "Personal 1", AccountType.Checking);
        var personal2 = new Account(Guid.NewGuid(), "Personal 2", AccountType.Checking);
        personal1.Credit(1000);
        personal2.Credit(1000);

        _accountRepo.GetByIdAsync(personal1.Id, default).Returns(personal1);
        _accountRepo.GetByIdAsync(personal2.Id, default).Returns(personal2);

        var act = () => _bridge.ExecuteProLaboreAsync(personal1.Id, personal2.Id, 100, "Test", DateTime.UtcNow);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Bridge operations require accounts from different profiles.");
    }

    [Fact]
    public async Task Bridge_WhenBothCorporate_ShouldThrow()
    {
        var corp1 = new Account(Guid.NewGuid(), "Corp 1", AccountType.Checking, Guid.NewGuid());
        var corp2 = new Account(Guid.NewGuid(), "Corp 2", AccountType.Checking, Guid.NewGuid());
        corp1.Credit(5000);
        corp2.Credit(5000);

        _accountRepo.GetByIdAsync(corp1.Id, default).Returns(corp1);
        _accountRepo.GetByIdAsync(corp2.Id, default).Returns(corp2);

        var act = () => _bridge.ExecuteCapitalInjectionAsync(corp1.Id, corp2.Id, 100, "Test", DateTime.UtcNow);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Bridge operations require accounts from different profiles.");
    }

    [Fact]
    public async Task CapitalInjection_FromCorporateToPersonal_ShouldThrow()
    {
        var corp = new Account(Guid.NewGuid(), "Corp", AccountType.Checking, Guid.NewGuid());
        var personal = new Account(Guid.NewGuid(), "Personal", AccountType.Checking);
        corp.Credit(10000);
        personal.Credit(1000);

        _accountRepo.GetByIdAsync(corp.Id, default).Returns(corp);
        _accountRepo.GetByIdAsync(personal.Id, default).Returns(personal);

        var act = () => _bridge.ExecuteCapitalInjectionAsync(corp.Id, personal.Id, 100, "Test", DateTime.UtcNow);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Capital injection must flow from Personal to Corporate.");
    }

    [Fact]
    public async Task ProLabore_FromPersonalToCorporate_ShouldThrow()
    {
        var personal = new Account(Guid.NewGuid(), "Personal", AccountType.Checking);
        var corp = new Account(Guid.NewGuid(), "Corp", AccountType.Checking, Guid.NewGuid());
        personal.Credit(10000);
        corp.Credit(1000);

        _accountRepo.GetByIdAsync(personal.Id, default).Returns(personal);
        _accountRepo.GetByIdAsync(corp.Id, default).Returns(corp);

        var act = () => _bridge.ExecuteProLaboreAsync(personal.Id, corp.Id, 100, "Test", DateTime.UtcNow);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Pró-labore/Dividend must flow from Corporate to Personal.");
    }
}
