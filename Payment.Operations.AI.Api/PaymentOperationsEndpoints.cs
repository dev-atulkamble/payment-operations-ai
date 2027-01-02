using Payment.Operations.AI.Api.Endpoints;

namespace Payment.Operations.AI.Api;

public static class PaymentOperationsEndpoints
{
    public static IEndpointRouteBuilder MapPaymentOperationsEndpoints(
        this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("/api")
            .WithTags("PaymentOperations");

        GetPaymentReferenceEndpoint.MapEndpoint(group);
        SearchPaymentsEndpoint.MapEndpoint(group);
        GetPaymentIncidentsEndpoint.MapEndpoint(group);

        return builder;
    }
}
