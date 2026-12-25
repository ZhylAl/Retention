using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Models;

namespace Retention.Data.Configurations;

internal sealed class ServiceTypesConfiguration : IEntityTypeConfiguration<ServiceType>
{
    public void Configure(EntityTypeBuilder<ServiceType> builder)
    {
        builder.Property(t => t.ServiceTypeId).HasDefaultValueSql("gen_random_uuid()");
        builder.HasIndex(t => t.Name).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint("CK_ServiceTypes_Name", """ "Name" ~ '[^[:space:]]' """));
    }
}
