using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Retention.Application.Customers.Dtos;
using Retention.Application.Interfaces;
using Retention.Application.Interfaces.Repositories;

namespace Retention.Application.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerHandler(
    ICustomerRepository repository,
    IRetentionDbContext context)
    : IRequestHandler<UpdateCustomerCommand, CustomerDto?>
{
    public async Task<CustomerDto?> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await repository.GetByIdForUpdateAsync(request.Id, cancellationToken);
        if (customer is null)
            return null;

        var profile = request.Profile;
        if (profile.DateOfBirth > DateOnly.FromDateTime(customer.RegisteredAtUtc))
        {
            throw new ValidationException([
                new ValidationFailure(nameof(profile.DateOfBirth), "Date of birth cannot be after registration.")
            ]);
        }

        customer.FirstName = profile.FirstName;
        customer.LastName = profile.LastName;
        customer.DateOfBirth = profile.DateOfBirth;
        customer.Email = profile.Email;
        customer.PhoneNumber = profile.PhoneNumber;
        customer.MaritalStatus = profile.MaritalStatus;
        customer.HasChildren = profile.HasChildren;
        customer.HasPet = profile.HasPet;
        customer.Address = profile.Address;

        await context.SaveChangesAsync(cancellationToken);

        return new CustomerDto(customer.CustomerId, customer.FirstName, customer.LastName, customer.Status.ToString());
    }
}
