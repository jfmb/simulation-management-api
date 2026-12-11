using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using SimulationManagement.Infrastructure;
using SimulationManagement.Infrastructure.Persistence;

namespace SimulationManagement.Tests.Persistence;

public sealed class PostgresHealthCheckTests
{
    [Fact]
    [Trait("Category", "Integration")]
    public async Task DatabaseHealthCheck_ReportsHealthy_WithInitialMigrationApplied()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        Assert.False(
            string.IsNullOrWhiteSpace(connectionString),
            "Set ConnectionStrings__DefaultConnection and start the Docker Compose PostgreSQL service.");

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(connectionString!);

        using var provider = services.BuildServiceProvider();
        var healthReport = await provider.GetRequiredService<HealthCheckService>().CheckHealthAsync();
        var dbContext = provider.GetRequiredService<SimulationManagementDbContext>();
        var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();
        var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

        Assert.Equal(HealthStatus.Healthy, healthReport.Status);
        Assert.Contains(appliedMigrations, migration => migration.EndsWith("_InitialCreate", StringComparison.Ordinal));
        Assert.Empty(pendingMigrations);
    }
}
