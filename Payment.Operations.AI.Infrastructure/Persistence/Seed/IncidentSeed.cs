using Payment.Operations.AI.Domain.Enums;

namespace Payment.Operations.AI.Infrastructure.Persistence.Seed;

public sealed record IncidentSeed(
    string PaymentReference,
    string Description,
    IncidentSeverity Severity,
    string? Remarks);
