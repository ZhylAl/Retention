using MediatR;
using Retention.Application.Customers.Dtos;
using Retention.Application.Interfaces.Repositories;

namespace Retention.Application.Customers.Queries.GetCustomers;

public sealed class GetCustomersHandler(ICustomerRepository repository)
    : IRequestHandler<GetCustomersQuery, IReadOnlyList<CustomerDto>>
{
    public async Task<IReadOnlyList<CustomerDto>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await repository.SearchAsync(request.Search, cancellationToken);

        return customers.Select(c => new CustomerDto(c.CustomerId, c.FirstName, c.LastName, c.Status.ToString()))
            .ToList();
    }
}
