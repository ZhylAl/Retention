using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class CustomerOfferConfiguration : IEntityTypeConfiguration<CustomerOffer>
{
    public void Configure(EntityTypeBuilder<CustomerOffer> builder)
    {
        builder.HasKey(o => o.CustomerOfferId);
        builder.Property(o => o.OfferedDiscountPercentage).HasPrecision(5, 2);
        builder.Property(o => o.OfferedMonthlyPrice).HasPrecision(10, 2);
        builder.HasOne(o => o.Promotion).WithMany().HasForeignKey(o => o.PromotionId);

        builder.Property(o => o.CustomerOfferId).HasDefaultValueSql("gen_random_uuid()");
        builder.HasOne(o => o.Contract).WithMany(c => c.Offers)
            .HasForeignKey(o => new { o.ContractId, o.CustomerId })
            .HasPrincipalKey(c => new { c.ContractId, c.CustomerId });
        builder.HasAlternateKey(o => new { o.CustomerOfferId, o.ContractId });
        builder.HasIndex(o => new { o.CustomerId, o.Status, o.ValidUntilUtc });
        builder.ToTable(t => t.HasCheckConstraint("CK_CustomerOffers_Terms", """
            "ValidUntilUtc" > "CreatedAtUtc" AND "OfferedTerms" ~ '[^[:space:]]'
            AND "OfferedDiscountPercentage" BETWEEN 0 AND 100
            AND "OfferedMonthlyPrice" BETWEEN 0 AND 99999999.99
            AND "OfferedContractDurationMonths" IN (12, 36, 60)
            AND "OfferedDiscountDurationMonths" BETWEEN 1 AND "OfferedContractDurationMonths"
            """));
    }
}
