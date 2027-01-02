using Payment.Operations.AI.Application.Payments.GetPaymentIncidents;

namespace Payment.Operations.AI.Api.Endpoints
{
    public static class GetPaymentIncidentsEndpoint
    {
        public static RouteGroupBuilder MapEndpoint(RouteGroupBuilder routeGroupBuilder)
        {
            routeGroupBuilder.MapGet("{paymentReference}/incidents", HandleAsync)
                .WithSummary("Get payment incidents")
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound);

            return routeGroupBuilder;
        }

        private static async Task<IResult> HandleAsync(
            GetPaymentIncidentsHandler handler,
            string paymentReference,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(paymentReference))
                throw new ArgumentException("Payment reference is required.");

            var query = new GetPaymentIncidentsQuery(paymentReference);
            var response = await handler.HandleAsync(query, cancellationToken);
            return Results.Ok(response);
        }
    }
}
