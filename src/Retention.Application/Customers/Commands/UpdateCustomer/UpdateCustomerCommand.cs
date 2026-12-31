using MediatR;
using Retention.Application.Customers.Dtos;

namespace Retention.Application.Customers.Commands.UpdateCustomer;

public sealed record UpdateCustomerCommand(Guid Id, CustomerProfile Profile) : IRequest<CustomerDto?>;
