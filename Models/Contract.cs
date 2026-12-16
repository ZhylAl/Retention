using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Retention.Enums;

namespace Retention.Models;

public class Contract
{
    [Key]
    public Guid ContractId { get; set; }

    [Required, MaxLength(64)]
    public required string ContractNumber { get; set; }

    public Guid CustomerId { get; set; }
    public Guid ServiceId { get; set; }
    public DateOnly SignedDate { get; set; }
    public DateOnly StartDate { get; set; }
    public int DurationMonths { get; set; }
    public DateOnly EndDate { get; private set; }

    [Precision(10, 2)]
    public decimal MonthlyPrice { get; set; }

    [Precision(5, 2)]
    public decimal DiscountPercentage { get; set; }

    // The first day charged at full price.
    public DateOnly? DiscountEndDate { get; set; }
    public required ContractStatus Status { get; set; }
    public DateOnly? CancelledDate { get; set; }

    [ForeignKey(nameof(CustomerId))]
    public Customer Customer { get; set; } = null!;
    [ForeignKey(nameof(ServiceId))]
    public Service Service { get; set; } = null!;
    public ICollection<CustomerOffer> Offers { get; } = new List<CustomerOffer>();
    public ICollection<Communication> Communications { get; } = new List<Communication>();
}
