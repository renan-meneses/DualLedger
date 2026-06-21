using DualLedger.Domain.Enums;

namespace DualLedger.Domain.Entities;

public sealed class Transaction
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public Guid? InvoiceId { get; private set; }
    public Guid? CategoryId { get; private set; }
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public DateTime CompetenceDate { get; private set; }
    public DateTime? PaymentDate { get; private set; }
    public TransactionStatus Status { get; private set; }
    public int CurrentInstallment { get; private set; }
    public int TotalInstallments { get; private set; }
    public string Description { get; private set; } = default!;
    public Guid? RelatedTransactionId { get; private set; }

    private Transaction() { }

    public Transaction(
        Guid accountId,
        decimal amount,
        TransactionType type,
        DateTime competenceDate,
        string description,
        Guid? categoryId = null,
        Guid? invoiceId = null,
        int currentInstallment = 1,
        int totalInstallments = 1,
        Guid? relatedTransactionId = null)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        Amount = amount;
        Type = type;
        CompetenceDate = competenceDate;
        Description = description;
        CategoryId = categoryId;
        InvoiceId = invoiceId;
        CurrentInstallment = currentInstallment;
        TotalInstallments = totalInstallments;
        Status = TransactionStatus.Pending;
        RelatedTransactionId = relatedTransactionId;
    }

    public bool IsInstallment => TotalInstallments > 1;

    public bool IsBridgeTransaction => RelatedTransactionId is not null;

    public void Post(DateTime paymentDate)
    {
        PaymentDate = paymentDate;
        Status = TransactionStatus.Posted;
    }

    public void Cancel()
    {
        Status = TransactionStatus.Cancelled;
    }
}
