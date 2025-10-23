namespace Cargo4You_domain.Entities;

public class Auditable :Base
{
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
}