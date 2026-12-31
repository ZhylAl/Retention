using Microsoft.EntityFrameworkCore;
using Retention.Application.Interfaces;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence;

public sealed class RetentionDbContext(DbContextOptions<RetentionDbContext> options)
    : DbContext(options), IRetentionDbContext
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<ArchivedContract> ArchivedContracts => Set<ArchivedContract>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromotionService> PromotionServices => Set<PromotionService>();
    public DbSet<PromotionCondition> PromotionConditions => Set<PromotionCondition>();
    public DbSet<CustomerOffer> CustomerOffers => Set<CustomerOffer>();
    public DbSet<Communication> Communications => Set<Communication>();
    public DbSet<CommunicationAttempt> CommunicationAttempts => Set<CommunicationAttempt>();

    public Task RefreshCustomerStatusesAsync(CancellationToken cancellationToken) =>
        Database.ExecuteSqlRawAsync("SELECT retention_refresh_customer_statuses()", cancellationToken);

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.HasPostgresExtension("btree_gist");
        model.ApplyConfigurationsFromAssembly(typeof(RetentionDbContext).Assembly);

        // Restrict deletes so references to historical records stay valid.
        foreach (var entity in model.Model.GetEntityTypes())
        {
            foreach (var key in entity.GetForeignKeys())
                key.DeleteBehavior = DeleteBehavior.Restrict;

            foreach (var property in entity.GetProperties().ToArray())
            {
                var type = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
                if (!type.IsEnum) continue;

                var builder = model.Entity(entity.ClrType);
                builder.Property(property.Name).HasConversion<string>().HasMaxLength(48);
                var names = string.Join(", ", Enum.GetNames(type).Select(name => $"'{name}'"));
                builder.ToTable(table => table.HasCheckConstraint(
                    $"CK_{entity.GetTableName()}_{property.Name}",
                    $"\"{property.Name}\" IN ({names})"));
            }
        }
    }
}
