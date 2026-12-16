using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Models;

namespace Retention.Data.Configurations;

internal sealed class ContractConfiguration : IEntityTypeConfiguration<Contract>
{
    public void Configure(EntityTypeBuilder<Contract> builder)
    {
        builder.Property(c => c.ContractId).HasDefaultValueSql("gen_random_uuid()");
        builder.HasIndex(c => c.ContractNumber).IsUnique();
        builder.HasIndex(c => c.EndDate);
        builder.HasIndex(c => new { c.CustomerId, c.Status });
        builder.HasAlternateKey(c => new { c.ContractId, c.CustomerId });
        builder.Property(c => c.EndDate).HasComputedColumnSql(
            """("StartDate" + make_interval(months => "DurationMonths"))::date""", stored: true);

        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Contracts_Number", """ "ContractNumber" ~ '[^[:space:]]' """);
            table.HasCheckConstraint("CK_Contracts_Duration", """ "DurationMonths" IN (12, 36, 60) """);
            table.HasCheckConstraint("CK_Contracts_Dates", """ "SignedDate" <= "StartDate" """);
            table.HasCheckConstraint("CK_Contracts_Price", """ "MonthlyPrice" BETWEEN 0 AND 99999999.99 """);
            table.HasCheckConstraint("CK_Contracts_Discount", """
                ("DiscountPercentage" = 0 AND "DiscountEndDate" IS NULL)
                OR ("DiscountPercentage" > 0 AND "DiscountPercentage" <= 100
                    AND "DiscountEndDate" IS NOT NULL AND "DiscountEndDate" > "StartDate"
                    AND "DiscountEndDate" <= "EndDate")
                """);
            table.HasCheckConstraint("CK_Contracts_Cancellation", """
                ("Status" = 'Cancelled' AND "CancelledDate" IS NOT NULL
                    AND "CancelledDate" >= "SignedDate" AND "CancelledDate" < "EndDate")
                OR ("Status" <> 'Cancelled' AND "CancelledDate" IS NULL)
                """);
        });
    }
}
