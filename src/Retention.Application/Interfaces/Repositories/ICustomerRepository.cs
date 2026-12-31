using Retention.Core.Entities;

namespace Retention.Application.Interfaces.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Customer?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Customer>> SearchAsync(string? search, CancellationToken cancellationToken);

    void Add(Customer customer);
}
