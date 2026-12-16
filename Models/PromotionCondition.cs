using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Retention.Enums;

namespace Retention.Models;

public class PromotionCondition
{
    [Key]
    public Guid PromotionConditionId { get; set; }
    public Guid PromotionId { get; set; }
    public required ConditionArgument Argument { get; set; }
    public required ComparisonOperator Operator { get; set; }
    public required string Value { get; set; }

    // All conditions within one group must match. Any matching group qualifies.
    public int GroupNumber { get; set; } = 1;
    [ForeignKey(nameof(PromotionId))]
    public Promotion Promotion { get; set; } = null!;
}
