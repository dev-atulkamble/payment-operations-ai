using Microsoft.AspNetCore.Mvc;
using Payment.Operations.AI.Application.Payments.SearchPayments;
using Payment.Operations.AI.Domain.Enums;

namespace Payment.Operations.AI.Api.Endpoints;

public static class SearchPaymentsEndpoint
{
    public static RouteGroupBuilder MapEndpoint(RouteGroupBuilder routeGroupBuilder)
    {
        routeGroupBuilder.MapGet("/payments", GetPayments)
            .WithSummary("Get payment summary")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status400BadRequest);

        return routeGroupBuilder;
    }

    private static async Task<IResult> GetPayments(
        [FromServices] SearchPaymentsHandler handler,
        [FromQuery] PaymentStatus? status,
        [FromQuery] string? currency,
        [FromQuery] DateTimeOffset? fromDate,
        [FromQuery] DateTimeOffset? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page < 0)
            throw new ArgumentException("Page must be greater than zero.");

        if (fromDate > toDate)
            throw new ArgumentException("FromDate cannot be later than ToDate.");

        var query = new SearchPaymentsQuery(
            status,
            currency,
            fromDate,
            toDate,
            page,
            pageSize);

        var response = await handler.HandleAsync(
            query,
            cancellationToken);

        return Results.Ok(response);
    }
}
