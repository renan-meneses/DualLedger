namespace DualLedger.Domain.Entities;

public sealed class Company
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string RegisteredName { get; private set; } = default!;
    public string TaxId { get; private set; } = default!;

    private Company() { }

    public Company(Guid userId, string registeredName, string taxId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        RegisteredName = registeredName;
        TaxId = taxId;
    }
}
