using Fintranet.Congestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fintranet.Congestion.Infrastructure.Db;

public class CongestionDbContext : DbContext
{
    public DbSet<CityConfig> CityConfigs => Set<CityConfig>();
    public DbSet<TollRule> TollRules => Set<TollRule>();
    public DbSet<TollFreeDate> TollFreeDates => Set<TollFreeDate>();
    public DbSet<TollFreeVehicle> TollFreeVehicles => Set<TollFreeVehicle>();

    public CongestionDbContext(DbContextOptions<CongestionDbContext> options)
        : base(options)
    {
    }
}
