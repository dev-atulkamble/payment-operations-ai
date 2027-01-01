namespace Payment.Operations.AI.Application.Payments.SearchPayments;

public sealed record PaymentSummaryResponse(
    Guid Id,
    string PaymentReference,
    decimal Amount,
    string Currency,
    string Status,
    DateTimeOffset CreatedAt);
