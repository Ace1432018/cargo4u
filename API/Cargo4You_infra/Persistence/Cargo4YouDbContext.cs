using Cargo4You_domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cargo4You_infra.Persistence;

public class Cargo4YouDbContext: DbContext
{
    public Cargo4YouDbContext(DbContextOptions<Cargo4YouDbContext> options)
        : base(options)
    {
    }

    public DbSet<Package> Packages { get; set; }
    public DbSet<CustomerRequest> CustomerRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}