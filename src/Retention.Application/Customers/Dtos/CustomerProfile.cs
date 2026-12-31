using Retention.Core.Enums;

namespace Retention.Application.Customers.Dtos;

public record CustomerProfile
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required DateOnly DateOfBirth { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public MaritalStatus? MaritalStatus { get; init; }
    public bool? HasChildren { get; init; }
    public bool? HasPet { get; init; }
    public required string Address { get; init; }
}
