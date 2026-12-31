using Retention.Core.Enums;

namespace Retention.Core.Entities;

public class CommunicationAttempt
{
    public int CommunicationAttemptId { get; set; }
    public Guid CommunicationId { get; set; }
    public int AttemptNumber { get; set; }
    public DateTime AttemptedAtUtc { get; set; }
    public required AttemptStatus Status { get; set; }
    public string? ErrorMessage { get; set; }

    public Communication Communication { get; set; } = null!;
}
