using Microsoft.EntityFrameworkCore;
using Payment.Operations.AI.Application.Common;

namespace Payment.Operations.AI.Application.Payments.GetPaymentByReference;

public sealed class GetPaymentByReferenceHandler(IApplicationDbContext applicationDbContext)
{
    public async Task<PaymentResponse?> HandleAsync(
        GetPaymentByReferenceQuery query,
        CancellationToken cancellationToken)
    {
        var payment = await applicationDbContext.Payments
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
