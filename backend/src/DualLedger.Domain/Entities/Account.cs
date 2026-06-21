using DualLedger.Domain.Enums;

namespace DualLedger.Domain.Entities;

public sealed class Account
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid? CompanyId { get; private set; }
    public string Name { get; private set; } = default!;
    public AccountType Type { get; private set; }
    public decimal Balance { get; private set; }

    private Account() { }

    public Account(Guid userId, string name, AccountType type, Guid? companyId = null)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Name = name;
        Type = type;
        Balance = 0;
        CompanyId = companyId;
    }

    public bool IsPersonal => CompanyId is null;

    public void Credit(decimal amount)
    {
        Balance += amount;
    }

    public void Debit(decimal amount)
    {
        Balance -= amount;
    }
}
