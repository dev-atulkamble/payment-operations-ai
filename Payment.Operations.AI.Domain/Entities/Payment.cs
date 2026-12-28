using Payment.Operations.AI.Domain.Enums;

namespace Payment.Operations.AI.Domain.Entities;

public class Payment
{
    public Guid Id { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string Currency { get; private set; } = string.Empty;
    public string PaymentReference { get; private set; } = string.Empty;
    public string? FailureReason { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public ICollection<PaymentIncident> Incidents { get; private set; } = new List<PaymentIncident>();

    public Payment() { }
    public Payment(
        string paymentReference,
        decimal amount,
        string currency)
    {
        if (string.IsNullOrWhiteSpace(paymentReference))
            throw new ArgumentException("Payment reference is required.");

        if (amount <= 0)
            throw new ArgumentException("Payment amount must be positive.");

        if (string.IsNullOrWhiteSpace(currency) ||
             currency.Trim().Length != 3)
            throw new ArgumentException("A valid currancy code is required.");

        Id = Guid.NewGuid();
        PaymentReference = paymentReference;
        Amount = amount;
        Currency = currency;
        Status = PaymentStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void MarkAsFailed(string failureReason)
    {
        if (string.IsNullOrWhiteSpace(failureReason))
            throw new ArgumentException("Failure reason is required.");

        Status = PaymentStatus.Failed;
        FailureReason = failureReason;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkAsCompleted()
    {
        Status = PaymentStatus.Completed;
        FailureReason = null;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
