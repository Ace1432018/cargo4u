namespace Cargo4You_domain.Entities;

public class Package : Base
{
    public decimal Weight { get; set; }
    
    public decimal Height { get; set; }
    
    public decimal Width { get; set; }
    
    public decimal Depth { get; set; }

    public decimal Volume => Height * Width * Depth;
}