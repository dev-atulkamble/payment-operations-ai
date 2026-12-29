using Microsoft.EntityFrameworkCore;

namespace Payment.Operations.AI.Application.Common;

public interface IApplicationDbContext
{
    DbSet<Payment.Operations.AI.Domain.Entities.Payment> Payments { get; }
    DbSet<Payment.Operations.AI.Domain.Entities.PaymentIncident> PaymentIncidents { get; }
    DbSet<Payment.Operations.AI.Domain.Entities.KnowledgeDocument> KnowledgeDocuments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
