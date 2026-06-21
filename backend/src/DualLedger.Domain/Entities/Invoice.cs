using DualLedger.Domain.Enums;

namespace DualLedger.Domain.Entities;

public sealed class Invoice
{
    public Guid Id { get; private set; }
    public Guid CreditCardId { get; private set; }
    public int MonthReference { get; private set; }
    public int YearReference { get; private set; }
    public DateOnly DueDate { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    private readonly List<Transaction> _transactions = new();
    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    private Invoice() { }

    public Invoice(Guid creditCardId, int monthReference, int yearReference, DateOnly dueDate)
    {
        Id = Guid.NewGuid();
        CreditCardId = creditCardId;
        MonthReference = monthReference;
        YearReference = yearReference;
        DueDate = dueDate;
        Status = InvoiceStatus.Open;
        TotalAmount = 0;
    }

    public void AddTransaction(Transaction transaction)
    {
        _transactions.Add(transaction);
        TotalAmount += transaction.Amount;
    }

    public void Close()
    {
        Status = InvoiceStatus.Closed;
    }

    public void MarkAsPaid()
    {
        Status = InvoiceStatus.Paid;
    }
}
