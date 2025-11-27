using Fintranet.Congestion.Domain.Entities;
using Fintranet.Congestion.Domain.Interfaces;
using Fintranet.Congestion.Infrastructure.Db;

namespace Fintranet.Congestion.Infrastructure.Repositories;

public class TollFreeVehicleRepository : ITollFreeVehicleRepository
{
    private readonly CongestionDbContext _db;

    public TollFreeVehicleRepository(CongestionDbContext db)
    {
        _db = db;
    }

    public IEnumerable<TollFreeVehicle> GetByCity(string city)
        => _db.TollFreeVehicles.Where(v => v.City == city).ToList();
}
