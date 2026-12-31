using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class CommunicationConfiguration : IEntityTypeConfiguration<Communication>
{
    public void Configure(EntityTypeBuilder<Communication> builder)
    {
        builder.HasKey(m => m.CommunicationId);

        builder.Property(m => m.CommunicationId).HasDefaultValueSql("gen_random_uuid()");
        builder.HasOne(m => m.Contract).WithMany(c => c.Communications)
            .HasForeignKey(m => new { m.ContractId, m.CustomerId })
            .HasPrincipalKey(c => new { c.ContractId, c.CustomerId });
        builder.HasOne(m => m.CustomerOffer).WithMany()
            .HasForeignKey(m => new { m.CustomerOfferId, m.ContractId })
            .HasPrincipalKey(o => new { o.CustomerOfferId, o.ContractId });
        builder.HasIndex(m => new { m.CustomerId, m.ScheduledAtUtc });
        builder.HasIndex(m => new { m.Status, m.ScheduledAtUtc });
        builder.Property(m => m.AttemptCount).HasDefaultValue(0).ValueGeneratedOnAddOrUpdate();

        builder.HasIndex(m => new { m.CustomerOfferId, m.CommunicationType, m.CommunicationReason })
            .IsUnique().HasFilter(""" "CustomerOfferId" IS NOT NULL """);
        // Contract reminders must be unique even when linked to an offer.
        builder.HasIndex(m => new { m.ContractId, m.CommunicationType, m.CommunicationReason })
            .IsUnique().HasFilter(""" "CustomerOfferId" IS NULL OR "CommunicationReason" IN ('ContractExpiring7Days', 'ContractExpiring30Days') """);

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Communications_Reason", """
                "CommunicationReason" NOT IN ('OfferCreated', 'OfferReminder') OR "CustomerOfferId" IS NOT NULL
                """);
            t.HasCheckConstraint("CK_Communications_StatusAndTime", """
                ("Status" = 'Sent') = ("SentAtUtc" IS NOT NULL) AND "AttemptCount" >= 0
                """);
        });
    }
}
