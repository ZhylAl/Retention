using Retention.Core.Enums;

namespace Retention.Core.Entities;

public class CustomerOffer
{
    public Guid CustomerOfferId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ContractId { get; set; }
    public Guid PromotionId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ValidUntilUtc { get; set; }

    public decimal OfferedDiscountPercentage { get; set; }
    public int OfferedDiscountDurationMonths { get; set; }

    public decimal OfferedMonthlyPrice { get; set; }
    public int OfferedContractDurationMonths { get; set; }
    public required string OfferedTerms { get; set; }
    public required OfferStatus Status { get; set; }

    public Contract Contract { get; set; } = null!;
    public Promotion Promotion { get; set; } = null!;
}
