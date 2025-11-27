using Fintranet.Congestion.Application.Services;
using Fintranet.Congestion.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;
using Fintranet.Congestion.Domain;
using Fintranet.Congestion.Infrastructure.DAL.SeedData;
using Fintranet.Congestion.Infrastructure.Repositories;

namespace Fintranet.Congestion.Tests
{
    public class TaxCalculatorServiceTests
    {
        private readonly TaxCalculatorService _service;
        private readonly CongestionDbContext _dbContext;

        public TaxCalculatorServiceTests()
        {
            var options = new DbContextOptionsBuilder<CongestionDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            _dbContext = new CongestionDbContext(options);

            // Seed data
            SeedData.Seed(_dbContext);

            _service = new TaxCalculatorService(
                new TollRuleRepository(_dbContext),
                new CityConfigRepository(_dbContext),
                new TollFreeDateRepository(_dbContext),
                new TollFreeVehicleRepository(_dbContext)
            );
        }

        [Fact]
        public void CalculateDailyTax_Gothenburg_Car_ShouldReturnCorrectAmount()
        {
            // Arrange
            var dates = new[]
            {
                new DateTime(2013, 01, 14, 21, 0, 0),
                new DateTime(2013, 01, 15, 21, 0, 0),
            };

            // Act
            var tax = _service.CalculateDailyTax("Gothenburg", VehicleType.Car, dates);

            // Assert
            Assert.Equal(0, tax); // این روزها خارج از ساعات ترافیک هست، باید صفر باشه
        }

        [Fact]
        public void CalculateDailyTax_Gothenburg_Motorcycle_ShouldReturnZero()
        {
            // Arrange
            var dates = new[]
            {
                new DateTime(2013, 02, 07, 06, 23, 27),
                new DateTime(2013, 02, 07, 15, 27, 0)
            };

            // Act
            var tax = _service.CalculateDailyTax("Gothenburg", VehicleType.Motorcycle, dates);

            // Assert
            Assert.Equal(0, tax); // موتور سیکلت معاف است
        }

        [Fact]
        public void CalculateDetailed_ShouldApplySingleChargeRule()
        {
            // Arrange
            var dates = new[]
            {
                new DateTime(2013, 02, 08, 06, 20, 27),
                new DateTime(2013, 02, 08, 06, 27, 0),
                new DateTime(2013, 02, 08, 06, 35, 0)
            };

            // Act
            var result = _service.CalculateDetailed("Gothenburg", VehicleType.Car, dates);

            // Assert
            Assert.Equal(13, result.TotalFee); // بیشترین مبلغ بین 60 دقیقه فقط اعمال میشه
            Assert.Equal(1, result.Windows.Count); // تنها یک بازه حساب شده
        }
    }
}
