using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Models;

namespace Retention.Data.Configurations;

internal sealed class ArchivedContractsConfiguration : IEntityTypeConfiguration<ArchivedContract>
{
    public void Configure(EntityTypeBuilder<ArchivedContract> builder)
    {
        builder.Property(a => a.ArchivedContractId).HasDefaultValueSql("gen_random_uuid()");
        builder.Property(a => a.DeletedAtUtc).HasDefaultValueSql("clock_timestamp()");
        builder.HasIndex(a => a.ContractId);
        builder.HasIndex(a => new { a.CustomerId, a.DeletedAtUtc });
    }
}
