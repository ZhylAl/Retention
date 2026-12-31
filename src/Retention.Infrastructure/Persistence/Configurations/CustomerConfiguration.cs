using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.CustomerId);
        builder.Property(c => c.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.LastName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(254);
        builder.Property(c => c.PhoneNumber).HasMaxLength(32);
        builder.Property(c => c.Address).HasMaxLength(500).IsRequired();

        builder.Property(c => c.CustomerId).HasDefaultValueSql("gen_random_uuid()");

        builder.ToTable(table =>
        {
            // Either contact field may be missing, as long as the other contains
            // at least one non-whitespace character. This does not validate the format.
            table.HasCheckConstraint("CK_Customers_Contact", """
                COALESCE("Email", '') ~ '[^[:space:]]' OR COALESCE("PhoneNumber", '') ~ '[^[:space:]]'
                """);

            // Require non-blank profile fields and compare the date of birth
            // with the UTC calendar date of registration.
            table.HasCheckConstraint("CK_Customers_Profile", """
                "FirstName" ~ '[^[:space:]]' AND "LastName" ~ '[^[:space:]]'
                AND "Address" ~ '[^[:space:]]'
                AND "DateOfBirth" <= ("RegisteredAtUtc" AT TIME ZONE 'UTC')::date
                """);
        });
    }
}
