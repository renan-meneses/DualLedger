namespace DualLedger.Domain.Entities;

public sealed class CreditCard
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public string Name { get; private set; } = default!;
    public decimal LimitTotal { get; private set; }
    public decimal LimitAvailable { get; private set; }
    public int ClosingDay { get; private set; }
    public int DueDay { get; private set; }

    private CreditCard() { }

    public CreditCard(Guid accountId, string name, decimal limitTotal, int closingDay, int dueDay)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        Name = name;
        LimitTotal = limitTotal;
        LimitAvailable = limitTotal;
        ClosingDay = closingDay;
        DueDay = dueDay;
    }

    public void ReserveLimit(decimal amount)
    {
        if (amount > LimitAvailable)
            throw new InvalidOperationException($"Insufficient available limit. Available: {LimitAvailable}, Requested: {amount}");
        LimitAvailable -= amount;
    }

    public void ReleaseLimit(decimal amount)
    {
        LimitAvailable = Math.Min(LimitTotal, LimitAvailable + amount);
    }
}
