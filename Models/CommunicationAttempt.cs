using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Retention.Enums;

namespace Retention.Models;

public class CommunicationAttempt
{
    [Key]
    public int CommunicationAttemptId { get; set; }
    public Guid CommunicationId { get; set; }
    public int AttemptNumber { get; set; }
    public DateTime AttemptedAtUtc { get; set; }
    public required AttemptStatus Status { get; set; }
    public string? ErrorMessage { get; set; }

    [ForeignKey(nameof(CommunicationId))]
    public Communication Communication { get; set; } = null!;
}
