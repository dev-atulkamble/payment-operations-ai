using Microsoft.EntityFrameworkCore;
using Payment.Operations.AI.Application.Common;

namespace Payment.Operations.AI.Application.Payments.GetPaymentByReference;

public sealed class GetPaymentByReferenceHandler(IApplicationDbContext dbContext)
{
    public async Task<Payment.Operations.AI.Domain.Entities.Payment?> GetPaymentByReferenceAsync(
        string paymentReference,
        CancellationToken cancellationToken)
    {
        return await dbContext.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PaymentReference == paymentReference,
            cancellationToken);
    }
}
