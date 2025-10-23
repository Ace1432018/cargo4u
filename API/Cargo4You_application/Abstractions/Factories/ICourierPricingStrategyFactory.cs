using Cargo4You_domain.Abstractions;

namespace Cargo4You_application.Abstractions.Factories;

public interface ICourierPricingStrategyFactory
{
    ICourierPricingStrategy GetStrategy(string courierName);
    IEnumerable<ICourierPricingStrategy> GetAllStrategies();
}
