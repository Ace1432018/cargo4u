using Cargo4You_application.Abstractions.Factories;
using Cargo4You_application.Services.Abstractions;
using Cargo4You_domain.Entities;
using Cargo4You_domain.ValueObjects;

namespace Cargo4You_application.Services.Implementations;

public class PriceCalculatorService : IPriceCalculatorService
{
    private readonly ICourierPricingStrategyFactory _strategyFactory;

    public PriceCalculatorService(ICourierPricingStrategyFactory strategyFactory)
    {
        _strategyFactory = strategyFactory;
    }

    public PriceResult CalculatePackage(Package package)
    {
        var results = new List<(string courier, decimal price)>();
        var strategies = _strategyFactory.GetAllStrategies();

        foreach (var strategy in strategies)
        {
            if (strategy.CanHandle(package))
            {
                try
                {
                    var price = strategy.CalculatePrice(package);
                    results.Add((strategy.CourierName, price));
                }
                catch (ArgumentException)
                {
                    continue;
                }
            }
        }

        if (!results.Any())
            throw new InvalidOperationException("No courier can deliver this package");

        var best = results.OrderBy(r => r.price).First();

        return new PriceResult
        {
            CourierName = best.courier,
            Price = best.price
        };
    }
}