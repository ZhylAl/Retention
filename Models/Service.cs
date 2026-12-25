using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Retention.Models;

public class Service
{
    [Key]
    public Guid ServiceId { get; set; }

    // Foreign key to the row in ServiceTypes that identifies this service's type.
    // For example, 300 Mbps and 1 Gbps plans have different ServiceIds,
    // but both use the same ServiceTypeId for Internet.
    public Guid ServiceTypeId { get; set; }

    [MaxLength(150)]
    public required string Name { get; set; }

    public required string Description { get; set; }

    [Precision(10, 2)]
    public decimal BaseMonthlyPrice { get; set; }
    public bool IsAvailable { get; set; }

    [ForeignKey(nameof(ServiceTypeId))]
    public ServiceType ServiceType { get; set; } = null!;
    public ICollection<PromotionService> PromotionServices { get; } = new List<PromotionService>();
}
