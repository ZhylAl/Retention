using Retention.Core.Enums;

namespace Retention.Core.Entities;

public sealed class ArchivedContract
{
    public Guid ArchivedContractId { get; private set; }
    public DateTime DeletedAtUtc { get; private set; }

    // Keep the original IDs even if the related records are later deleted.
    public Guid ContractId { get; private set; }
    public string ContractNumber { get; private set; } = null!;
    public Guid CustomerId { get; private set; }
    public Guid ServiceId { get; private set; }
    public DateOnly SignedDate { get; private set; }
    public DateOnly StartDate { get; private set; }
    public int DurationMonths { get; private set; }
    public DateOnly EndDate { get; private set; }

    public decimal MonthlyPrice { get; private set; }

    public decimal DiscountPercentage { get; private set; }

    public DateOnly? DiscountEndDate { get; private set; }
    public ContractStatus Status { get; private set; }
    public DateOnly? CancelledDate { get; private set; }
}
