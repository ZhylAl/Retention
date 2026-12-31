using Microsoft.EntityFrameworkCore;
using Retention.Application.Interfaces.Repositories;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Repositories;

internal sealed class CustomerRepository(RetentionDbContext context) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return context.Customers
            .AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.CustomerId == id, cancellationToken);
    }

    public void Add(Customer customer)
    {
        context.Customers.Add(customer);
    }
}
