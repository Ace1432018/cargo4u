using Cargo4You_application.Abstractions.Factories;
using Cargo4You_domain.Abstractions;

namespace Cargo4You_application.Factories;

public class CourierPricingStrategyFactory : ICourierPricingStrategyFactory
{
    private readonly IEnumerable<ICourierPricingStrategy> _strategies;

    public CourierPricingStrategyFactory(IEnumerable<ICourierPricingStrategy> strategies)
    {
        _strategies = strategies;
    }

    public ICourierPricingStrategy GetStrategy(string courierName)
    {
        var strategy = _strategies.FirstOrDefault(s => s.CourierName == courierName);

        if (strategy == null)
            throw new ArgumentException($"No pricing strategy found for courier: {courierName}");

        return strategy;
    }

    public IEnumerable<ICourierPricingStrategy> GetAllStrategies()
    {
        return _strategies;
    }
}
