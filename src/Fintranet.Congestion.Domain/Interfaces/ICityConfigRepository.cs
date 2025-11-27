using Fintranet.Congestion.Domain.Entities;

namespace Fintranet.Congestion.Domain.Interfaces;

public interface ICityConfigRepository
{
    CityConfig? GetByCity(string city);
}
