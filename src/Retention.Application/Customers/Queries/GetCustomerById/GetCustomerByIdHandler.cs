using MediatR;
using Retention.Application.Customers.Dtos;
using Retention.Application.Interfaces.Repositories;

namespace Retention.Application.Customers.Queries.GetCustomerById;

public sealed class GetCustomerByIdHandler(ICustomerRepository repository)
    : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (customer is null)
            return null;

        return new CustomerDto(customer.CustomerId, customer.FirstName, customer.LastName, customer.Status.ToString());
    }
}
