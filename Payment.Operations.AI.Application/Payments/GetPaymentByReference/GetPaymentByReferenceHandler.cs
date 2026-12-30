using Microsoft.EntityFrameworkCore;
using Payment.Operations.AI.Application.Common;

namespace Payment.Operations.AI.Application.Payments.GetPaymentByReference;

public sealed class GetPaymentByReferenceHandler(IApplicationDbContext dbContext)
{
    public async Task<PaymentResponse?> HandleAsync(
        GetPaymentByReferenceQuery query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.PaymentReference))
            throw new ArgumentException("Payment reference is required.");

        var payment = await dbContext.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PaymentReference == query.PaymentReference,
            cancellationToken);

        if (payment is null)
            return null;

        return new PaymentResponse(
            payment.Id,
            payment.Amount,
            payment.Currency,
            payment.Status.ToString(),
            payment.PaymentReference,
            payment.FailureReason,
            payment.CreatedAt,
            payment.UpdatedAt);
    }
}
