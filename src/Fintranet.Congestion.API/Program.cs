using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//ToDo: Add DbContext later


//ToDo: DI for services and repositories

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


//ToDo: Seed data

//ToDo: Minimal API endpoint


app.Run();
