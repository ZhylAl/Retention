namespace Retention.Application.Customers.Dtos;

public sealed record CustomerDto(Guid CustomerId, string FirstName, string LastName, string Status);
