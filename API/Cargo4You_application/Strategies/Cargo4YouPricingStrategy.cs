using Cargo4You_domain.Abstractions;
using Cargo4You_domain.Entities;

namespace Cargo4You_application.Strategies;

public class Cargo4YouPricingStrategy : ICourierPricingStrategy
{
    public string CourierName => "Cargo4You";

    public bool CanHandle(Package package)
    {
        return package.Weight <= 20 && package.Volume <= 2000;
    }

    public decimal CalculatePrice(Package package)
    {
        if (!CanHandle(package))
            throw new ArgumentException("Parcel exceeds Cargo4You limits");

        decimal dimensionPrice = package.Volume <= 1000 ? 10m : 20m;

        decimal weightPrice = package.Weight <= 2 ? 15m :
            package.Weight <= 15 ? 18m : 35m;

        return Math.Max(dimensionPrice, weightPrice);
    }
}
