using Fintranet.Congestion.Domain.Entities;

namespace Fintranet.Congestion.Domain.Interfaces;

public interface ITollRuleRepository
{
    
    IEnumerable<TollRule> GetByCity(string city);
}