using Fintranet.Congestion.Domain.Entities;
using Fintranet.Congestion.Domain.Interfaces;
using Fintranet.Congestion.Infrastructure.Db;

namespace Fintranet.Congestion.Infrastructure.Repositories;

public class TollRuleRepository : ITollRuleRepository
{
    private readonly CongestionDbContext _db;

    public TollRuleRepository(CongestionDbContext db)
    {
        _db = db;
    }

    

    public IEnumerable<TollRule> GetByCity(string city)
        => _db.TollRules.Where(r => r.City == city).ToList();
}
