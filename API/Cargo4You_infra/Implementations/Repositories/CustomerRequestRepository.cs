using Cargo4You_application.Abstractions.Repositories;
using Cargo4You_domain.Entities;
using Cargo4You_infra.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cargo4You_infra.Implementations.Repositories;

public class CustomerRequestRepository : ICustomerRequestRepository
{
    private readonly Cargo4YouDbContext _context;

    public CustomerRequestRepository(Cargo4YouDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(CustomerRequest request)
    {
        _context.CustomerRequests.Add(request);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<CustomerRequest>> GetAllAsync()
    {
        return await _context.CustomerRequests
            .OrderByDescending(r => r.RequestedAt)
            .ToListAsync();
    }
}