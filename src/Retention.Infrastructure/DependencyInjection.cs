using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Retention.Application.Interfaces;
using Retention.Application.Interfaces.Repositories;
using Retention.Infrastructure.Persistence;
using Retention.Infrastructure.Persistence.Repositories;

namespace Retention.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<IRetentionDbContext, RetentionDbContext>(
            options => options.UseNpgsql(connectionString));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IContractRepository, ContractRepository>();
        return services;
    }
}
