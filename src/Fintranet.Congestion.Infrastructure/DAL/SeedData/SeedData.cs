using Fintranet.Congestion.Domain.Entities;
using Fintranet.Congestion.Domain;
using Fintranet.Congestion.Infrastructure.Db;


namespace Fintranet.Congestion.Infrastructure.DAL.SeedData;

public static class SeedData
{
    public static void Seed(CongestionDbContext db)
    {
        if (db.CityConfigs.Any()) return;

        db.CityConfigs.Add(new CityConfig { CityName = "Gothenburg", MaxDailyFee = 60, TollFreeInJuly = true });

        db.TollRules.AddRange(new[]
        {
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("06:00"), To = TimeSpan.Parse("06:29"), Amount = 8 },
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("06:30"), To = TimeSpan.Parse("06:59"), Amount = 13 },
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("07:00"), To = TimeSpan.Parse("07:59"), Amount = 18 },
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("08:00"), To = TimeSpan.Parse("08:29"), Amount = 13 },
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("08:30"), To = TimeSpan.Parse("14:59"), Amount = 8 },
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("15:00"), To = TimeSpan.Parse("15:29"), Amount = 13 },
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("15:30"), To = TimeSpan.Parse("16:59"), Amount = 18 },
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("17:00"), To = TimeSpan.Parse("17:59"), Amount = 13 },
            new TollRule { City = "Gothenburg", From = TimeSpan.Parse("18:00"), To = TimeSpan.Parse("18:29"), Amount = 8 },
        });

        var holidays2013 = new[]
        {
            new DateTime(2013,1,1),
            new DateTime(2013,3,28),
            new DateTime(2013,3,29),
            new DateTime(2013,4,1),
            new DateTime(2013,4,30),
            new DateTime(2013,5,1),
            new DateTime(2013,5,8),
            new DateTime(2013,5,9),
            new DateTime(2013,6,5),
            new DateTime(2013,6,6),
            new DateTime(2013,6,21),
            new DateTime(2013,11,1),
            new DateTime(2013,12,24),
            new DateTime(2013,12,25),
            new DateTime(2013,12,26),
            new DateTime(2013,12,31),
        };
        foreach (var d in holidays2013) db.TollFreeDates.Add(new TollFreeDate { City = "Gothenburg", Date = d.Date });

        db.TollFreeVehicles.AddRange(new[]
        {
            new TollFreeVehicle { City = "Gothenburg", VehicleType = VehicleType.Motorcycle },
            new TollFreeVehicle { City = "Gothenburg", VehicleType = VehicleType.Tractor },
            new TollFreeVehicle { City = "Gothenburg", VehicleType = VehicleType.Emergency },
            new TollFreeVehicle { City = "Gothenburg", VehicleType = VehicleType.Diplomat },
            new TollFreeVehicle { City = "Gothenburg", VehicleType = VehicleType.Foreign },
            new TollFreeVehicle { City = "Gothenburg", VehicleType = VehicleType.Military },
            new TollFreeVehicle { City = "Gothenburg", VehicleType = VehicleType.Bus },
        });

        db.SaveChanges();
    }
}

