using System.ComponentModel.DataAnnotations;

namespace Retention;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public required string FirstName { get; set; }

    [Required]
    [MaxLength(100)]
    public required string LastName { get; set; }

    public DateOnly DateOfBirth { get; set; }
}
