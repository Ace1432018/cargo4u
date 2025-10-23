using Cargo4You_application.Abstractions.Factories;
using Cargo4You_application.Abstractions.Repositories;
using Cargo4You_application.Factories;
using Cargo4You_application.Services.Abstractions;
using Cargo4You_application.Services.Implementations;
using Cargo4You_application.Strategies;
using Cargo4You_domain.Abstractions;
using Cargo4You_infra.Implementations.Repositories;
using Cargo4You_infra.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<Cargo4YouDbContext>(options =>
    options.UseInMemoryDatabase("Cargo4YouDb"));

builder.Services.AddScoped<ICustomerRequestRepository, CustomerRequestRepository>();

builder.Services.AddScoped<ICourierPricingStrategy, Cargo4YouPricingStrategy>();
builder.Services.AddScoped<ICourierPricingStrategy, ShipFasterPricingStrategy>();
builder.Services.AddScoped<ICourierPricingStrategy, MaltaShipPricingStrategy>();

builder.Services.AddScoped<ICourierPricingStrategyFactory, CourierPricingStrategyFactory>();
builder.Services.AddScoped<IPriceCalculatorService, PriceCalculatorService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Use Swagger in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();