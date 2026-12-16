using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Retention.Enums;

namespace Retention.Models;

public class CustomerOffer
{
    [Key]
    public Guid CustomerOfferId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ContractId { get; set; }
    public Guid PromotionId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ValidUntilUtc { get; set; }

    [Precision(5, 2)]
    public decimal OfferedDiscountPercentage { get; set; }
    public int OfferedDiscountDurationMonths { get; set; }

    [Precision(10, 2)]
    public decimal OfferedMonthlyPrice { get; set; }
    public int OfferedContractDurationMonths { get; set; }
    public required string OfferedTerms { get; set; }
    public required OfferStatus Status { get; set; }

    public Contract Contract { get; set; } = null!;
    [ForeignKey(nameof(PromotionId))]
    public Promotion Promotion { get; set; } = null!;
}
