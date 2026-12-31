using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class PromotionsConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.HasKey(p => p.PromotionId);
        builder.Property(p => p.Name).HasMaxLength(150);
        builder.Property(p => p.DiscountPercentage).HasPrecision(5, 2);

        builder.Property(p => p.PromotionId).HasDefaultValueSql("gen_random_uuid()");
        builder.HasIndex(p => new { p.Status, p.EndDate });
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Promotions_Dates", """
                "EndDate" >= "StartDate" AND "UpdatedAtUtc" >= "CreatedAtUtc"
                """);
            t.HasCheckConstraint("CK_Promotions_Terms", """
                "Name" ~ '[^[:space:]]' AND "DiscountDurationMonths" > 0
                AND "DiscountPercentage" BETWEEN 0 AND 100
                AND ("PromotionType" <> 'FreeMonths' OR "DiscountPercentage" = 100)
                """);
        });
    }
}
