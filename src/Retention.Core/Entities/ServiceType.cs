namespace Retention.Core.Entities;

public class ServiceType
{
    public Guid ServiceTypeId { get; set; }

    public required string Name { get; set; }

    public ICollection<Service> Services { get; } = new List<Service>();
}
