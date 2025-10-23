using Cargo4You_domain.Entities;

namespace Cargo4You_domain.Abstractions;

public interface ICourierPricingStrategy
{
    string CourierName { get; }
    decimal CalculatePrice(Package package);
    bool CanHandle(Package package);
}
