using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class PromotionServiceConfiguration : IEntityTypeConfiguration<PromotionService>
{
    public void Configure(EntityTypeBuilder<PromotionService> builder)
    {
        builder.HasKey(ps => new { ps.PromotionId, ps.ServiceId });
        builder.HasOne(ps => ps.Promotion).WithMany(p => p.PromotionServices)
            .HasForeignKey(ps => ps.PromotionId);
        builder.HasOne(ps => ps.Service).WithMany(s => s.PromotionServices)
            .HasForeignKey(ps => ps.ServiceId);
    }
}
