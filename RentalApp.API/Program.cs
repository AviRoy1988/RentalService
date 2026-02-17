using Microsoft.EntityFrameworkCore;
using RentalApp.API.Data;
using RentalApp.API.Middlewares;
using RentalApp.API.Models;
using RentalApp.API.Pricing;
using RentalApp.API.Repositories;
using RentalApp.API.Services;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting web application");

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext());

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddDbContext<RentalDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<PriceConfig>(builder.Configuration.GetSection("PriceConfig"));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IRentalRepository, RentalRepository>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<IPriceCalculator, SmallCarPricingCalculator>();
builder.Services.AddScoped<IPriceCalculator,CombiPriceCalculator>();
builder.Services.AddScoped<IPriceCalculator, TruckPriceCalculator>();

builder.Services.AddScoped<PriceCalculatorSelector>();



var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseMiddleware<GlobalExceptionMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

try
{
    Log.Information("Starting application");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.Information("Shutting down application");
    Log.CloseAndFlush();
}


