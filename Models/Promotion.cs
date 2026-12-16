using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Retention.Enums;

namespace Retention.Models;

public class Promotion
{
    [Key]
    public Guid PromotionId { get; set; }

    [MaxLength(150)]
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required PromotionType PromotionType { get; set; }

    [Precision(5, 2)]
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
