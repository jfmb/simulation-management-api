using Microsoft.EntityFrameworkCore;

namespace SimulationManagement.Infrastructure.Persistence;

public sealed class SimulationManagementDbContext(DbContextOptions<SimulationManagementDbContext> options)
    : DbContext(options);
