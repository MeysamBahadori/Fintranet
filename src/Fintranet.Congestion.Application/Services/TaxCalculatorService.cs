using Fintranet.Congestion.Domain;
using Fintranet.Congestion.Domain.Entities;
using Fintranet.Congestion.Domain.Interfaces;

namespace Fintranet.Congestion.Application.Services;

public class TaxCalculatorService : ITaxCalculator
{
    private readonly ITollRuleRepository _ruleRepo;
    private readonly ICityConfigRepository _cityRepo;
    private readonly ITollFreeDateRepository _dateRepo;
    private readonly ITollFreeVehicleRepository _vehicleRepo;
    private const int WindowMinutes = 60;

    public TaxCalculatorService(ITollRuleRepository ruleRepo,
                                ICityConfigRepository cityRepo,
                                ITollFreeDateRepository dateRepo,
                                ITollFreeVehicleRepository vehicleRepo)
    {
        _ruleRepo = ruleRepo;
        _cityRepo = cityRepo;
        _dateRepo = dateRepo;
        _vehicleRepo = vehicleRepo;
    }

    public int CalculateDailyTax(string city, VehicleType vehicleType, DateTime[] dates)
    {
        var result = CalculateDetailed(city, vehicleType, dates);
        return result.TotalFee;
    }

    public (int TotalFee, List<(DateTime WindowStart, int MaxFee)> Windows) CalculateDetailed(string city, VehicleType vehicleType, DateTime[] dates)
    {
        if (dates == null || dates.Length == 0) return (0, new List<(DateTime, int)>());

        var cityConfig = _cityRepo.GetByCity(city) ?? throw new InvalidOperationException("City config missing");
        var rules = _ruleRepo.GetByCity(city).ToList();
        var holidays = _dateRepo.GetByCity(city).Select(d => d.Date).ToHashSet();
        var tollFreeVehicles = _vehicleRepo.GetByCity(city).Select(v => v.VehicleType).ToHashSet();

        if (tollFreeVehicles.Contains(vehicleType)) return (0, new List<(DateTime, int)>());

        var ordered = dates.OrderBy(d => d).ToArray();
        var filtered = ordered.Where(d => !IsTollFreeDate(d, cityConfig, holidays)).ToArray();
        if (!filtered.Any()) return (0, new List<(DateTime, int)>());

        int total = 0;
        DateTime windowStart = filtered[0];
        int maxFee = GetFeeForTime(filtered[0], rules);
        var windows = new List<(DateTime, int)>();

        for (int i = 1; i < filtered.Length; i++)
        {
            var current = filtered[i];
            var fee = GetFeeForTime(current, rules);
            var minutes = (current - windowStart).TotalMinutes;

            if (minutes <= WindowMinutes)
            {
                if (fee > maxFee) maxFee = fee;
            }
            else
            {
                total += maxFee;
                windows.Add((windowStart, maxFee));
                windowStart = current;
                maxFee = fee;
            }
        }

        total += maxFee;
        windows.Add((windowStart, maxFee));

        if (total > cityConfig.MaxDailyFee) total = cityConfig.MaxDailyFee;
        return (total, windows);
    }

    private int GetFeeForTime(DateTime dt, IEnumerable<TollRule> rules)
    {
        var t = dt.TimeOfDay;
        var rule = rules.FirstOrDefault(r => t >= r.From && t <= r.To);
        return rule?.Amount ?? 0;
    }

    private bool IsTollFreeDate(DateTime dt, CityConfig config, HashSet<DateTime> holidays)
    {
        if (dt.DayOfWeek == DayOfWeek.Saturday || dt.DayOfWeek == DayOfWeek.Sunday) return true;
        if (config.TollFreeInJuly && dt.Month == 7) return true;
        if (holidays.Contains(dt.Date)) return true;
        if (holidays.Contains(dt.Date.AddDays(1))) return true;
        return false;
    }
}

