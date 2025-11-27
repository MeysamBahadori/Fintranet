using Fintranet.Congestion.Domain.Entities;
using Fintranet.Congestion.Domain.Interfaces;
using Fintranet.Congestion.Infrastructure.Db;

namespace Fintranet.Congestion.Infrastructure.Repositories;

public class TollFreeDateRepository : ITollFreeDateRepository
{
    private readonly CongestionDbContext _db;

    public TollFreeDateRepository(CongestionDbContext db)
    {
        _db = db;
    }

    public IEnumerable<TollFreeDate> GetByCity(string city)
        => _db.TollFreeDates.Where(d => d.City == city).ToList();
}
