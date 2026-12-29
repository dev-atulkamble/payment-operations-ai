using Microsoft.EntityFrameworkCore;
using Payment.Operations.AI.Domain.Entities;
using Payment.Operations.AI.Domain.Enums;

namespace Payment.Operations.AI.Infrastructure.Persistence.Seed;

public sealed class DatabaseSeeder
{
    private readonly PaymentOperationsDbContext _dbContext;

    public DatabaseSeeder(PaymentOperationsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        // 1. Seed payments
        var paymentSeeds = new[]
        {
            new PaymentSeed("PAY-SEPA-1001", 1250.00m, "EUR", "Completed"),
            new PaymentSeed("PAY-SEPA-1002", 250.50m, "EUR", "Failed"),
            new PaymentSeed("PAY-SEPA-1003", 890.00m, "EUR", "Pending"),
            new PaymentSeed("PAY-SEPA-1004", 4200.00m, "EUR", "Completed"),
            new PaymentSeed("PAY-SEPA-1005", 75.25m, "EUR", "Failed"),
            new PaymentSeed("PAY-SEPA-1006", 1500.00m, "EUR", "Pending"),
            new PaymentSeed("PAY-SEPA-1007", 320.00m, "EUR", "Completed"),
            new PaymentSeed("PAY-SEPA-1008", 670.00m, "EUR", "Failed"),
            new PaymentSeed("PAY-SEPA-1009", 2100.00m, "EUR", "Pending"),
            new PaymentSeed("PAY-SEPA-1010", 999.99m, "EUR", "Completed")
        };

        var payments = new Dictionary<string, Payment.Operations.AI.Domain.Entities.Payment>();

        foreach (var seed in paymentSeeds)
        {
            var payment = await _dbContext.Payments
                .FirstOrDefaultAsync(
                    p => p.PaymentReference == seed.Reference,
                    cancellationToken);

            if (payment is null)
            {
                payment = new Payment.Operations.AI.Domain.Entities.Payment(
                    seed.Reference,
                    seed.Amount,
                    seed.Currency);

                switch (seed.Status)
                {
                    case "Failed":
                        payment.MarkAsFailed(
                            "Payment processing failed. Further investigation required.");
                        break;

                    case "Completed":
                        payment.MarkAsCompleted();
                        break;
                }

                _dbContext.Payments.Add(payment);
            }

            payments[seed.Reference] = payment;
        }

        // Save payments first so their IDs are persisted.
        await _dbContext.SaveChangesAsync(cancellationToken);

        // 2. Seed payment incidents
        var incidentSeeds = new[]
        {
            new IncidentSeed(
                "PAY-SEPA-1002",
                "Insufficient funds reported by the originating bank.",
                IncidentSeverity.High,
                "Customer account balance was insufficient."),

            new IncidentSeed(
                "PAY-SEPA-1003",
                "Payment is awaiting processing confirmation.",
                IncidentSeverity.Low,
                null),

            new IncidentSeed(
                "PAY-SEPA-1005",
                "Beneficiary bank rejected the payment.",
                IncidentSeverity.High,
                "Beneficiary bank details were reviewed."),

            new IncidentSeed(
                "PAY-SEPA-1006",
                "Payment processing queue experienced a delay.",
                IncidentSeverity.Medium,
                null),

            new IncidentSeed(
                "PAY-SEPA-1008",
                "Payment gateway returned a temporary error.",
                IncidentSeverity.Critical,
                "Gateway issue was investigated."),

            new IncidentSeed(
                "PAY-SEPA-1009",
                "Payment is awaiting bank acknowledgement.",
                IncidentSeverity.Medium,
                null),

            new IncidentSeed(
                "PAY-SEPA-1004",
                "Initial processing delay was detected.",
                IncidentSeverity.Low,
                "Payment subsequently completed successfully.")
        };

        foreach (var seed in incidentSeeds)
        {
            var payment = payments[seed.PaymentReference];

            var incidentExists = await _dbContext.PaymentIncidents
                .AnyAsync(
                    i => i.PaymentId == payment.Id &&
                         i.Description == seed.Description,
                    cancellationToken);

            if (incidentExists)
                continue;

            var incident = new PaymentIncident(
                payment.Id,
                seed.Description,
                seed.Severity);

            if (!string.IsNullOrWhiteSpace(seed.Remarks))
                incident.Resolve(seed.Remarks);

            _dbContext.PaymentIncidents.Add(incident);
        }

        // 3. Seed knowledge documents
        var documentSeeds = new[]
        {
            new DocumentSeed(
                "SEPA Payment Processing",
                "Payments",
                "SEPA credit transfers are processed through participating banks. " +
                "Payment processing may be delayed due to bank availability, " +
                "validation failures or operational interruptions.",
                "PayOps Internal Documentation"),

            new DocumentSeed(
                "Insufficient Funds Handling",
                "Payment Failures",
                "When a payment fails due to insufficient funds, verify the " +
                "available account balance and the bank's rejection response. " +
                "Do not automatically retry without checking the failure reason.",
                "PayOps Operations Handbook"),

            new DocumentSeed(
                "Invalid Beneficiary Details",
                "Payment Validation",
                "Invalid beneficiary information can result in payment rejection. " +
                "Validate the beneficiary account details and investigate the " +
                "bank response before initiating another payment.",
                "PayOps Operations Handbook"),

            new DocumentSeed(
                "Bank Connectivity Issues",
                "Incidents",
                "Temporary bank connectivity issues can delay payment processing. " +
                "Investigate gateway availability, integration logs and bank " +
                "acknowledgements before determining the next action.",
                "PayOps Incident Guide"),

            new DocumentSeed(
                "Payment Investigation Guidelines",
                "Operations",
                "When investigating a payment, check its current status, payment " +
                "reference, timestamps, failure reason and related incidents. " +
                "Record investigation findings and preserve the audit trail.",
                "PayOps Investigation Guide")
        };

        foreach (var seed in documentSeeds)
        {
            var documentExists = await _dbContext.KnowledgeDocuments
                .AnyAsync(
                    d => d.Title == seed.Title &&
                         d.Source == seed.Source,
                    cancellationToken);

            if (documentExists)
                continue;

            _dbContext.KnowledgeDocuments.Add(
                new KnowledgeDocument(
                    seed.Title,
                    seed.Category,
                    seed.Content,
                    seed.Source));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
