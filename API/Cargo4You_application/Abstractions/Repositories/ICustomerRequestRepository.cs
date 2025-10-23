using Cargo4You_domain.Entities;

namespace Cargo4You_application.Abstractions.Repositories;

public interface ICustomerRequestRepository
{
    Task AddAsync(CustomerRequest request);
    
    Task<IEnumerable<CustomerRequest>> GetAllAsync();
}