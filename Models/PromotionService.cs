using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Retention.Models;

[PrimaryKey(nameof(PromotionId), nameof(ServiceId))]
public class PromotionService
{
    public Guid PromotionId { get; set; }
    public Guid ServiceId { get; set; }
    [ForeignKey(nameof(PromotionId))]
    public Promotion Promotion { get; set; } = null!;
    [ForeignKey(nameof(ServiceId))]
    public Service Service { get; set; } = null!;
}
