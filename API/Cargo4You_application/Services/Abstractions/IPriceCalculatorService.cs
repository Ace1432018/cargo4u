using Cargo4You_domain.Entities;
using Cargo4You_domain.ValueObjects;

namespace Cargo4You_application.Services.Abstractions;

public interface IPriceCalculatorService
{ 
    PriceResult CalculatePackage(Package package);
}