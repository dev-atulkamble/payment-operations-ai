using Microsoft.Extensions.DependencyInjection;
using Payment.Operations.AI.Application.Payments.GetPaymentByReference;

namespace Payment.Operations.AI.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<GetPaymentByReferenceHandler>();
        return services;
    }
}
