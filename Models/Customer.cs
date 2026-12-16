using System.ComponentModel.DataAnnotations;
using Retention.Enums;

namespace Retention.Models;

public class Customer
{
    // PostgreSQL generates this ID when a new customer is inserted without one.
    // Related records use the same ID to identify the customer.
    [Key]
    public Guid CustomerId { get; set; }

    [MaxLength(100)]
    public required string FirstName { get; set; }

    [MaxLength(100)]
    public required string LastName { get; set; }

    public DateOnly DateOfBirth { get; set; }

    [EmailAddress, MaxLength(254)]
    public string? Email { get; set; }

    [Phone, MaxLength(32)]
    public string? PhoneNumber { get; set; }

    // Null means the customer has not provided the information.
    // For HasChildren and HasPet, false is an explicit "no".
    public MaritalStatus? MaritalStatus { get; set; }
    public bool? HasChildren { get; set; }
    public bool? HasPet { get; set; }

    [MaxLength(500)]
    public required string Address { get; set; }

    public DateTime RegisteredAtUtc { get; set; } = DateTime.UtcNow;
    public required CustomerStatus Status { get; set; }

    // This navigation gives access to the customer's contracts in C#.
    // The relationship is stored in the CustomerId column of the Contracts table.
    public ICollection<Contract> Contracts { get; } = new List<Contract>();
}
