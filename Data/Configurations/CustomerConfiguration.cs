using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Retention.Models;

namespace Retention.Data.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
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
