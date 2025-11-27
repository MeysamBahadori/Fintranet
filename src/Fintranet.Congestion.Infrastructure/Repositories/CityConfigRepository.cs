using Fintranet.Congestion.Domain.Interfaces;
using Fintranet.Congestion.Domain.Entities;
using Fintranet.Congestion.Infrastructure.Db;

namespace Fintranet.Congestion.Infrastructure.Repositories;

public class CityConfigRepository : ICityConfigRepository
{
    private readonly CongestionDbContext _db;

    public CityConfigRepository(CongestionDbContext db)
    {
        _db = db;
    }

    public CityConfig? GetByCity(string city)
        => _db.CityConfigs.FirstOrDefault(c => c.CityName == city);
}
