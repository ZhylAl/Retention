using MediatR;
using Retention.Application.Customers.Dtos;
using Retention.Application.Interfaces;
using Retention.Application.Interfaces.Repositories;
using Retention.Core.Entities;
using Retention.Core.Enums;

namespace Retention.Application.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerHandler(
    ICustomerRepository repository,
    IRetentionDbContext context)
    : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    public async Task<CustomerDto> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            MaritalStatus = request.MaritalStatus,
            HasChildren = request.HasChildren,
            HasPet = request.HasPet,
            Address = request.Address,
            Status = CustomerStatus.Inactive
        };

        repository.Add(customer);
        await context.SaveChangesAsync(cancellationToken);

        return new CustomerDto(customer.CustomerId, customer.FirstName, customer.LastName, customer.Status.ToString());
    }
}
