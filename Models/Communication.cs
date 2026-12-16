using System.ComponentModel.DataAnnotations;
using Retention.Enums;

namespace Retention.Models;

public class Communication
{
    [Key]
    public Guid CommunicationId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ContractId { get; set; }
    public Guid? CustomerOfferId { get; set; }
    public required CommunicationType CommunicationType { get; set; }
    public required CommunicationReason CommunicationReason { get; set; }
    public DateTime ScheduledAtUtc { get; set; }
    public DateTime? SentAtUtc { get; set; }
    public CommunicationStatus Status { get; set; }
    public int AttemptCount { get; private set; }

    public Contract Contract { get; set; } = null!;
    public CustomerOffer? CustomerOffer { get; set; }
    public ICollection<CommunicationAttempt> Attempts { get; } = new List<CommunicationAttempt>();
}
