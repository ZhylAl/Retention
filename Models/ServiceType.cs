using System.ComponentModel.DataAnnotations;

namespace Retention.Models;

public class ServiceType
{
    [Key]
    public Guid ServiceTypeId { get; set; }

    [Required, MaxLength(100)]
    public required string Name { get; set; }

    public ICollection<Service> Services { get; } = new List<Service>();
}
