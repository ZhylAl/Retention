using MediatR;
using Retention.Application.Customers.Dtos;

namespace Retention.Application.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery(string? Search) : IRequest<IReadOnlyList<CustomerDto>>;
