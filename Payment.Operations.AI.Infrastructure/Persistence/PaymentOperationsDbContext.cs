using Microsoft.EntityFrameworkCore;
using Payment.Operations.AI.Application.Common;
using Payment.Operations.AI.Domain.Entities;

namespace Payment.Operations.AI.Infrastructure.Persistence;

public class PaymentOperationsDbContext : DbContext, IApplicationDbContext
{
    public PaymentOperationsDbContext(DbContextOptions<PaymentOperationsDbContext> options) : base(options)
    {
    }

    public DbSet<Domain.Entities.Payment> Payments => Set<Domain.Entities.Payment>();
    public DbSet<PaymentIncident> PaymentIncidents => Set<PaymentIncident>();
    public DbSet<KnowledgeDocument> KnowledgeDocuments => Set<KnowledgeDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PaymentOperationsDbContext).Assembly);
    }
}
