namespace Cargo4You_domain.ValueObjects;

public class PriceResult
{
    public string CourierName { get; set; } = default!;
    
    public decimal Price { get; set; }
}