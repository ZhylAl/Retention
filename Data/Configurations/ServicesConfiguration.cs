using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Models;

namespace Retention.Data.Configurations;

internal sealed class ServicesConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.Property(s => s.ServiceId).HasDefaultValueSql("gen_random_uuid()");

        builder.ToTable(t => t.HasCheckConstraint("CK_Services_Tariff", """
            "BaseMonthlyPrice" BETWEEN 0 AND 99999999.99 AND "Name" ~ '[^[:space:]]'
            """));
    }
}
