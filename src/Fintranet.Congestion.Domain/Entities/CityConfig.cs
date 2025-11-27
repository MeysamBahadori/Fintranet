namespace Fintranet.Congestion.Domain.Entities;

public class CityConfig
{
    public int Id { get; set; }
    public string CityName { get; set; } = null!;
    public int MaxDailyFee { get; set; } = 60;
    public bool TollFreeInJuly { get; set; } = true;
}
