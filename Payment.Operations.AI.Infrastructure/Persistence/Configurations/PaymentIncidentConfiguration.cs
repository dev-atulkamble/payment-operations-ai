using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Operations.AI.Domain.Entities;

namespace Payment.Operations.AI.Infrastructure.Persistence.Configurations;

public class PaymentIncidentConfiguration : IEntityTypeConfiguration<PaymentIncident>
{
    public void Configure(EntityTypeBuilder<PaymentIncident> builder)
    {
        builder.ToTable("PaymentIncidents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.Severity)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.OccurredAt)
            .IsRequired();

        builder.Property(x => x.Remarks)
            .HasMaxLength(2000);

        builder.HasIndex(x => x.PaymentId);

        builder.HasIndex(x => x.Severity);
        builder.HasIndex(x => x.OccurredAt);
    }
}
