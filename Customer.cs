using System.ComponentModel.DataAnnotations;

namespace Retention;

public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }
}
