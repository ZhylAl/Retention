namespace Retention.Core.Entities;

public class Service
{
    public Guid ServiceId { get; set; }

    // Foreign key to the row in ServiceTypes that identifies this service's type.
    // For example, 300 Mbps and 1 Gbps plans have different ServiceIds,
    // but both use the same ServiceTypeId for Internet.
    public Guid ServiceTypeId { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public decimal BaseMonthlyPrice { get; set; }
    public bool IsAvailable { get; set; }

    public ServiceType ServiceType { get; set; } = null!;
    public ICollection<PromotionService> PromotionServices { get; } = new List<PromotionService>();
}
