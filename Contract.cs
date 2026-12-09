using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Retention;

public class Contract
{
    [Key]
    public int ContractId { get; set; }

    [Required]
    public required string ContractNumber { get; set; }

    public int CustomerId { get; set; }
    public int ServiceId { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; } = null!;
}
