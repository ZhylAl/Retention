using Retention.Core.Entities;

namespace Retention.Application.Interfaces.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    void Add(Customer customer);
}
