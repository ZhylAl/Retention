using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class ArchivedContractsConfiguration : IEntityTypeConfiguration<ArchivedContract>
{
    public void Configure(EntityTypeBuilder<ArchivedContract> builder)
    {
        builder.HasKey(a => a.ArchivedContractId);
        builder.Property(a => a.ContractNumber).HasMaxLength(64);
        builder.Property(a => a.MonthlyPrice).HasPrecision(10, 2);
        builder.Property(a => a.DiscountPercentage).HasPrecision(5, 2);

        builder.Property(a => a.ArchivedContractId).HasDefaultValueSql("gen_random_uuid()");
        builder.Property(a => a.DeletedAtUtc).HasDefaultValueSql("clock_timestamp()");
        builder.HasIndex(a => a.ContractId);
        builder.HasIndex(a => new { a.CustomerId, a.DeletedAtUtc });
    }
}
