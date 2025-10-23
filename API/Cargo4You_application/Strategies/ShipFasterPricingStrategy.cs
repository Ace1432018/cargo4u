using Cargo4You_domain.Abstractions;
using Cargo4You_domain.Entities;

namespace Cargo4You_application.Strategies;

public class ShipFasterPricingStrategy : ICourierPricingStrategy
{
    public string CourierName => "ShipFaster";

    public bool CanHandle(Package package)
    {
        return package.Weight > 10 && package.Weight <= 30 && package.Volume <= 1700;
    }

    public decimal CalculatePrice(Package package)
    {
        if (!CanHandle(package))
            throw new ArgumentException("Parcel not valid for ShipFaster");

        decimal dimensionPrice = package.Volume <= 1000 ? 11.99m : 21.99m;

        decimal weightPrice = package.Weight <= 15 ? 16.50m :
            package.Weight <= 25 ? 36.50m :
            40m + 0.417m * (package.Weight - 25);

        return Math.Max(dimensionPrice, weightPrice);
    }
}
