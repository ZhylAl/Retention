using Retention.Core.Enums;

namespace Retention.Core.Entities;

public class Promotion
{
    public Guid PromotionId { get; set; }

    public required string Name { get; set; }
    public required string Description { get; set; }
    public required PromotionType PromotionType { get; set; }

    public decimal DiscountPercentage { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int DiscountDurationMonths { get; set; }
    public required PromotionStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<PromotionService> PromotionServices { get; } = new List<PromotionService>();
    public ICollection<PromotionCondition> Conditions { get; } = new List<PromotionCondition>();
}
