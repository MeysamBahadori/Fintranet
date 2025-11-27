namespace Fintranet.Congestion.Domain.Interfaces;

public interface ITaxCalculator
{
    int CalculateDailyTax(string city, VehicleType vehicleType, DateTime[] dates);
    (int TotalFee, List<(DateTime WindowStart, int MaxFee)> Windows) CalculateDetailed(string city, VehicleType vehicleType, DateTime[] dates);
}
