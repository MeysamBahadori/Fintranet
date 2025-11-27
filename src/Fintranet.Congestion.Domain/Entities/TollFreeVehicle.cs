namespace Fintranet.Congestion.Domain.Entities;

public class TollFreeVehicle
{
    public int Id { get; set; }
    public string City { get; set; } = null!;
    public VehicleType VehicleType { get; set; }
}