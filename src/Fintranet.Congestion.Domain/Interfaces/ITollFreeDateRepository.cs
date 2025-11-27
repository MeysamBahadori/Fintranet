using Fintranet.Congestion.Domain.Entities;

namespace Fintranet.Congestion.Domain.Interfaces;

public interface ITollFreeDateRepository
{
    IEnumerable<TollFreeDate> GetByCity(string city);
}
