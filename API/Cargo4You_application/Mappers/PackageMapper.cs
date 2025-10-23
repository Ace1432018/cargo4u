using Cargo4You_application.Dtos;
using Cargo4You_domain.Entities;

namespace Cargo4You_application.Mappers;

public static class PackageMapper
{
    public static Package ToDomain(PackageDto dto)
    {
        return new Package
        {
            Weight = dto.Weight,
            Height = dto.Height,
            Width = dto.Width,
            Depth = dto.Depth
        };
    }

    public static CustomerRequest ToCustomerRequest(Package package, string courierName, decimal price)
    {
        return new CustomerRequest
        {
            Weight = package.Weight,
            Height = package.Height,
            Width = package.Width,
            Depth = package.Depth,
            BestCourierName = courierName,
            BestPrice = price,
            RequestedAt = DateTime.UtcNow
        };
    }
}