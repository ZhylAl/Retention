using MediatR;
using Retention.Application.Customers.Dtos;

namespace Retention.Application.Customers.Queries.GetCustomerById;

public sealed record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;
