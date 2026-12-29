using Payment.Operations.AI.Domain.Enums;

namespace Payment.Operations.AI.Domain.Entities;

public class PaymentIncident
{
    public Guid Id { get; private set; }
    public Guid PaymentId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public IncidentSeverity Severity { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public string? Remarks { get; private set; }
    public Payment Payment { get; private set; } = null!;
    public PaymentIncident() { }

    public PaymentIncident(
        Guid paymentId,
        string description,
        IncidentSeverity severity)
    {
        if (paymentId == Guid.Empty)
            throw new ArgumentException("Payment ID is required");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Incident description is required.");

        Id = Guid.NewGuid();
        PaymentId = paymentId;
        Description = description.Trim();
        Severity = severity;
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public void Resolve(string remarks)
    {
        if (string.IsNullOrWhiteSpace(remarks))
            throw new ArgumentException("Incident remarks are required");

        Remarks = remarks.Trim();
    }
}
