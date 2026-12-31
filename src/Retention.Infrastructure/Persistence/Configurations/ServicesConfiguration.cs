using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class ServicesConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.HasKey(s => s.ServiceId);
        builder.Property(s => s.Name).HasMaxLength(150);
        builder.Property(s => s.BaseMonthlyPrice).HasPrecision(10, 2);
        builder.HasOne(s => s.ServiceType).WithMany(t => t.Services).HasForeignKey(s => s.ServiceTypeId);

        builder.Property(s => s.ServiceId).HasDefaultValueSql("gen_random_uuid()");

        builder.ToTable(t => t.HasCheckConstraint("CK_Services_Tariff", """
            "BaseMonthlyPrice" BETWEEN 0 AND 99999999.99 AND "Name" ~ '[^[:space:]]'
            """));
    }
}
