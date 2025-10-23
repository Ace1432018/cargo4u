namespace Cargo4You_domain.Entities;

public class CustomerRequest : Auditable
{
    public decimal Weight { get; set; }
    
    public decimal Height { get; set; }
    
    public decimal Width { get; set; }
    
    public decimal Depth { get; set; }

    public decimal BestPrice { get; set; }
    
    public string BestCourierName { get; set; } = default!;
}