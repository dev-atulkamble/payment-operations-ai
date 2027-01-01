using Payment.Operations.AI.Domain.Enums;

namespace Payment.Operations.AI.Application.Payments.SearchPayments;

public sealed record SearchPaymentsQuery(
    PaymentStatus? Status,
    string? Currency,
    DateTimeOffset? FromDate,
    DateTimeOffset? ToDate,
    int PageNumber = 1,
    int PageSize = 10);
