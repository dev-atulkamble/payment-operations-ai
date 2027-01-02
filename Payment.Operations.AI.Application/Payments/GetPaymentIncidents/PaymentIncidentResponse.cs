namespace Payment.Operations.AI.Application.Payments.GetPaymentIncidents;

public sealed record PaymentIncidentResponse(
    Guid Id,
    string Description,
    string Severity,
    DateTimeOffset OccurredAt,
    string? Remarks);

public sealed record PaymentIncidentsResponse(
    string PaymentReference,
    IReadOnlyCollection<PaymentIncidentResponse> Incidents);
