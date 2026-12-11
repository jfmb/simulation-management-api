using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using SimulationManagement.Infrastructure;
using SimulationManagement.Infrastructure.Persistence;

namespace SimulationManagement.Tests.Persistence;

public sealed class InfrastructureRegistrationTests
{
    [Fact]
    public void AddInfrastructure_ConfiguresNpgsqlAndDatabaseHealthCheck()
    {
        var services = new ServiceCollection();
        services.AddInfrastructure("Host=localhost;Database=simulation_management;Username=simulation_user");

        using var provider = services.BuildServiceProvider();
        var dbContext = provider.GetRequiredService<SimulationManagementDbContext>();
        var healthChecks = provider.GetRequiredService<IOptions<HealthCheckServiceOptions>>().Value;

        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", dbContext.Database.ProviderName);
        Assert.Contains(healthChecks.Registrations, registration => registration.Name == "database");
    }
}
