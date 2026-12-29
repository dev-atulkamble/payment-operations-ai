namespace Payment.Operations.AI.Infrastructure.Persistence.Seed;

public sealed record PaymentSeed(
        string Reference,
        decimal Amount,
        string Currency,
        string Status);
