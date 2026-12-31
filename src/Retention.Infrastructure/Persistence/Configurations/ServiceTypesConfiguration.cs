using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class ServiceTypesConfiguration : IEntityTypeConfiguration<ServiceType>
{
    public void Configure(EntityTypeBuilder<ServiceType> builder)
    {
        builder.HasKey(t => t.ServiceTypeId);
        builder.Property(t => t.Name).HasMaxLength(100).IsRequired();

        builder.Property(t => t.ServiceTypeId).HasDefaultValueSql("gen_random_uuid()");
        builder.HasIndex(t => t.Name).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint("CK_ServiceTypes_Name", """ "Name" ~ '[^[:space:]]' """));
    }
}
