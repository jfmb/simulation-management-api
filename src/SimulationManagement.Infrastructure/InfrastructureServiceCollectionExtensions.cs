using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SimulationManagement.Infrastructure.Persistence;

namespace SimulationManagement.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<SimulationManagementDbContext>(options => options.UseNpgsql(connectionString));
        services.AddHealthChecks()
            .AddDbContextCheck<SimulationManagementDbContext>("database", tags: ["ready"]);

        return services;
    }
}
