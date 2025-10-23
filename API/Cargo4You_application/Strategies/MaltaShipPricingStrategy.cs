using Cargo4You_domain.Abstractions;
using Cargo4You_domain.Entities;

namespace Cargo4You_application.Strategies;

public class MaltaShipPricingStrategy : ICourierPricingStrategy
{
    public string CourierName => "MaltaShip";

    public bool CanHandle(Package package)
    {
        return package.Weight >= 10 && package.Volume >= 500;
    }

    public decimal CalculatePrice(Package package)
    {
        if (!CanHandle(package))
            throw new ArgumentException("Parcel not valid for MaltaShip");

        decimal dimensionPrice = package.Volume <= 1000 ? 9.50m :
            package.Volume <= 2000 ? 19.50m :
            package.Volume <= 5000 ? 48.50m :
            147.50m;

        decimal weightPrice = package.Weight <= 20 ? 16.99m :
            package.Weight <= 30 ? 33.99m :
            43.99m + 0.41m * (package.Weight - 30);

        return Math.Max(dimensionPrice, weightPrice);
    }
}
