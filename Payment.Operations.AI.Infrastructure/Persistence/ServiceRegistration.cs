using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Operations.AI.Application.Common;
using Payment.Operations.AI.Infrastructure.Persistence.Seed;

namespace Payment.Operations.AI.Infrastructure.Persistence;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PayOpsDb") ??
                             throw new InvalidOperationException("PayOpsDb connection string is required.");

        services.AddDbContext<PaymentOperationsDbContext>(options =>
                    options.UseNpgsql(connectionString));
        services.AddScoped<DatabaseSeeder>();
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<PaymentOperationsDbContext>());

        return services;
    }
}
