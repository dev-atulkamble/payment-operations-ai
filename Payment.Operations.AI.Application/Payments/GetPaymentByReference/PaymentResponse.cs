namespace Payment.Operations.AI.Application.Payments.GetPaymentByReference;

public sealed record PaymentResponse(
    Guid Id,
    decimal Amount,
    string Currency,
    string Status,
    string PaymentReference,
    string? FailureReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
