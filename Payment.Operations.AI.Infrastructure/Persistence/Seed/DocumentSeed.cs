namespace Payment.Operations.AI.Infrastructure.Persistence.Seed;

public sealed record DocumentSeed(
    string Title,
    string Category,
    string Content,
    string Source);
