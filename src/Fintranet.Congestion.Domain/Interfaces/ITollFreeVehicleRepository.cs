using Fintranet.Congestion.Domain.Entities;

namespace Fintranet.Congestion.Domain.Interfaces;

public interface ITollFreeVehicleRepository
{
    IEnumerable<TollFreeVehicle> GetByCity(string city);
}
