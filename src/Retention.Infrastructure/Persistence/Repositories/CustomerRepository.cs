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

    public Task<Customer?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken)
    {
        return context.Customers
            .AsTracking()
            .SingleOrDefaultAsync(customer => customer.CustomerId == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Customer>> SearchAsync(string? search, CancellationToken cancellationToken)
    {
        var query = context.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(c =>
                c.FirstName.ToLower().Contains(term) ||
                c.LastName.ToLower().Contains(term) ||
                (c.Email != null && c.Email.ToLower().Contains(term)) ||
                (c.PhoneNumber != null && c.PhoneNumber.Contains(term)));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public void Add(Customer customer)
    {
        context.Customers.Add(customer);
    }
}
