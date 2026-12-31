using MediatR;
using Retention.Application.Customers.Dtos;

namespace Retention.Application.Customers.Commands.CreateCustomer;

public sealed record CreateCustomerCommand : CustomerProfile, IRequest<CustomerDto>;
