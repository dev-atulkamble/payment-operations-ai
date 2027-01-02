using Microsoft.EntityFrameworkCore;
using Payment.Operations.AI.Application.Common;

namespace Payment.Operations.AI.Application.Payments.GetPaymentIncidents;

public sealed class GetPaymentIncidentsHandler(IApplicationDbContext applicationDbContext)
{
    public async Task<PaymentIncidentsResponse?> HandleAsync(
        GetPaymentIncidentsQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.PaymentReference))
            throw new ArgumentException("Payment reference is required.");

        var payment = await applicationDbContext.Payments
            .AsNoTracking()
            .Include(p => p.Incidents)
            .FirstOrDefaultAsync(p => p.PaymentReference == query.PaymentReference,
            cancellationToken);

        if (payment is null)
            return null;

        var incidents = payment.Incidents
            .OrderByDescending(i => i.OccurredAt)
            .Select(i => new PaymentIncidentResponse(
                i.Id,
                i.Description,
                i.Severity.ToString(),
                i.OccurredAt,
                i.Remarks))
            .ToList();

        return new PaymentIncidentsResponse(
            payment.PaymentReference,
            incidents);
    }
}
