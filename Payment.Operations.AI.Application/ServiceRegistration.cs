using Microsoft.Extensions.DependencyInjection;
using Payment.Operations.AI.Application.Payments.GetPaymentByReference;
using Payment.Operations.AI.Application.Payments.SearchPayments;

namespace Payment.Operations.AI.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<GetPaymentByReferenceHandler>();
        services.AddScoped<SearchPaymentsHandler>();
        return services;
    }
}
