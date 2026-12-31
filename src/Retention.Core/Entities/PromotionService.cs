namespace Retention.Core.Entities;

public class PromotionService
{
    public Guid PromotionId { get; set; }
    public Guid ServiceId { get; set; }
    public Promotion Promotion { get; set; } = null!;
    public Service Service { get; set; } = null!;
}
