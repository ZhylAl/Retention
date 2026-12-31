using Retention.Core.Enums;

namespace Retention.Core.Entities;

public class Contract
{
    public Guid ContractId { get; set; }

    public required string ContractNumber { get; set; }

    public Guid CustomerId { get; set; }
    public Guid ServiceId { get; set; }
    public DateOnly SignedDate { get; set; }
    public DateOnly StartDate { get; set; }
    public int DurationMonths { get; set; }
    public DateOnly EndDate { get; private set; }

    public decimal MonthlyPrice { get; set; }

    public decimal DiscountPercentage { get; set; }

    // The first day charged at full price.
    public DateOnly? DiscountEndDate { get; set; }
    public required ContractStatus Status { get; set; }
    public DateOnly? CancelledDate { get; set; }

    public bool TryCancel(DateOnly today)
    {
        if (Status != ContractStatus.Active || today < StartDate || today >= EndDate)
            return false;

        Status = ContractStatus.Cancelled;
        CancelledDate = today;
        return true;
    }

    public Customer Customer { get; set; } = null!;
    public Service Service { get; set; } = null!;
    public ICollection<CustomerOffer> Offers { get; } = new List<CustomerOffer>();
    public ICollection<Communication> Communications { get; } = new List<Communication>();
}
