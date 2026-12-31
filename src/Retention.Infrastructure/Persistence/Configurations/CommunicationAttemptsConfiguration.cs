using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class CommunicationAttemptsConfiguration : IEntityTypeConfiguration<CommunicationAttempt>
{
    public void Configure(EntityTypeBuilder<CommunicationAttempt> builder)
    {
        builder.HasKey(a => a.CommunicationAttemptId);
        builder.HasOne(a => a.Communication).WithMany(c => c.Attempts)
            .HasForeignKey(a => a.CommunicationId);

        builder.HasIndex(a => new { a.CommunicationId, a.AttemptNumber }).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint("CK_CommunicationAttempts_Number", """ "AttemptNumber" > 0 """));
    }
}
