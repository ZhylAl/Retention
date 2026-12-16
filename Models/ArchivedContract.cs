using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Retention.Enums;

namespace Retention.Models;

public sealed class ArchivedContract
{
    [Key]
    public Guid ArchivedContractId { get; private set; }
    public DateTime DeletedAtUtc { get; private set; }

    // Keep the original IDs even if the related records are later deleted.
    public Guid ContractId { get; private set; }
    [MaxLength(64)]
    public string ContractNumber { get; private set; } = null!;
    public Guid CustomerId { get; private set; }
    public Guid ServiceId { get; private set; }
    public DateOnly SignedDate { get; private set; }
    public DateOnly StartDate { get; private set; }
    public int DurationMonths { get; private set; }
    public DateOnly EndDate { get; private set; }

    [Precision(10, 2)]
    public decimal MonthlyPrice { get; private set; }

    [Precision(5, 2)]
    public decimal DiscountPercentage { get; private set; }

    public DateOnly? DiscountEndDate { get; private set; }
    public ContractStatus Status { get; private set; }
    public DateOnly? CancelledDate { get; private set; }
}
