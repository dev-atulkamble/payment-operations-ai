using Microsoft.AspNetCore.Mvc;
using Payment.Operations.AI.Application.Payments.GetPaymentByReference;

namespace Payment.Operations.AI.Api.Endpoints
{
    public static class GetPaymentReferenceEndpoint
    {
        public static RouteGroupBuilder MapEndpoint(RouteGroupBuilder builder)
        {
            builder.MapGet("/paymentReference", HandleAsync)
                .WithSummary("Get payment references")
                .Produces<PaymentResponse?>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status400BadRequest);

            return builder;
        }

        private static async Task<IResult> HandleAsync(
            [FromServices] GetPaymentByReferenceHandler handler,
            string paymentId,
            CancellationToken cancellationToken)
        {
            GetPaymentByReferenceQuery query = new(paymentId);

            if (string.IsNullOrWhiteSpace(query.PaymentReference))
                throw new ArgumentException("Payment reference is required.");

            var response = await handler.HandleAsync(query, cancellationToken);
            return Results.Ok(response);
        }
    }
}
