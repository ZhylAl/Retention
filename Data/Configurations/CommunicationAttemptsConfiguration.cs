using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Models;

namespace Retention.Data.Configurations;

internal sealed class CommunicationAttemptsConfiguration : IEntityTypeConfiguration<CommunicationAttempt>
{
    public void Configure(EntityTypeBuilder<CommunicationAttempt> builder)
    {
        builder.HasIndex(a => new { a.CommunicationId, a.AttemptNumber }).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint("CK_CommunicationAttempts_Number", """ "AttemptNumber" > 0 """));
    }
}
