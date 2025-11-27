using Fintranet.Congestion.Application.Services;
using Fintranet.Congestion.Domain.Interfaces;
using Fintranet.Congestion.Infrastructure.Db;
using Fintranet.Congestion.Infrastructure.DAL.SeedData;
using Fintranet.Congestion.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<CongestionDbContext>(options =>
    options.UseInMemoryDatabase("CongestionDb"));

// DI for services and repositories
builder.Services.AddScoped<ITaxCalculator, TaxCalculatorService>();
builder.Services.AddScoped<ICityConfigRepository, CityConfigRepository>();
builder.Services.AddScoped<ITollRuleRepository, TollRuleRepository>();
builder.Services.AddScoped<ITollFreeDateRepository, TollFreeDateRepository>();
builder.Services.AddScoped<ITollFreeVehicleRepository, TollFreeVehicleRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CongestionDbContext>();
    SeedData.Seed(db);
}

// Minimal API endpoint
app.MapPost("/tax/calculate", (ITaxCalculator calculator, TaxRequest request) =>
{
    try
    {
        var result = calculator.CalculateDetailed(request.City, request.VehicleType, request.Dates);
        return Results.Ok(new
        {
            TotalFee = result.TotalFee,
            Windows = result.Windows.Select(w => new { WindowStart = w.WindowStart, MaxFee = w.MaxFee })
        });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

app.Run();
