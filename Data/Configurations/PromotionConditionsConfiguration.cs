using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Models;

namespace Retention.Data.Configurations;

internal sealed class PromotionConditionsConfiguration : IEntityTypeConfiguration<PromotionCondition>
{
    public void Configure(EntityTypeBuilder<PromotionCondition> builder)
    {
        builder.Property(c => c.PromotionConditionId).HasDefaultValueSql("gen_random_uuid()");
        builder.HasIndex(c => new { c.PromotionId, c.GroupNumber });
        builder.ToTable(t => t.HasCheckConstraint("CK_PromotionConditions_Rule", """
            "GroupNumber" > 0 AND "Value" ~ '[^[:space:]]'
            AND (("Argument" IN ('ActiveService', 'ActiveServiceType')) = ("Operator" IN ('Exists', 'NotExists')))
            AND CASE
                WHEN "Argument" = 'ActiveService' THEN "Value" ~* '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$'
                WHEN "Argument" = 'ActiveServiceType' THEN "Value" ~* '^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$'
                WHEN "Argument" = 'NewContractDurationMonths' THEN "Value" IN ('12', '36', '60')
                WHEN "Argument" IN ('MonthlyPrice', 'TotalMonthlyPrice') THEN "Value" ~ '^[0-9]+([.][0-9]{1,2})?$'
                ELSE "Value" ~ '^[0-9]+$'
            END
            """));
    }
}
