using Microsoft.EntityFrameworkCore;
using Payment.Operations.AI.Application.Common;

namespace Payment.Operations.AI.Application.Payments.SearchPayments;

public sealed class SearchPaymentsHandler(IApplicationDbContext applicationDbContext)
{

    public async Task<PagedResponse<PaymentSummaryResponse>> HandleAsync(
        SearchPaymentsQuery query,
        CancellationToken cancellationToken)
    {
        var payments = applicationDbContext.Payments
            .AsNoTracking()
            .AsQueryable();

        if (query.Status.HasValue)
            payments = payments.Where(
                p => p.Status == query.Status.Value);

        if (!string.IsNullOrWhiteSpace(query.Currency))
            payments = payments.Where(
                p => p.Currency.Equals(
                    query.Currency.Trim()));

        if (query.FromDate.HasValue)
            payments = payments.Where(
                p => p.CreatedAt >= query.FromDate.Value);

        if (query.ToDate.HasValue)
            payments = payments.Where(
                p => p.CreatedAt <= query.ToDate.Value);

        var totalCount = await payments.CountAsync(cancellationToken);

        var items = await payments
                    .OrderByDescending(p => p.CreatedAt)
                    .ThenBy(p => p.PaymentReference)
                    .Skip((query.PageNumber - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .Select(p => new PaymentSummaryResponse(
                        p.Id,
                        p.PaymentReference,
                        p.Amount,
                        p.Currency,
                        p.Status.ToString(),
                        p.CreatedAt
                        ))
                    .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(
                        totalCount / (double)query.PageSize);

        return new PagedResponse<PaymentSummaryResponse>(
            items,
            query.PageNumber,
            query.PageSize,
            totalCount,
            totalPages
            );


    }
}
