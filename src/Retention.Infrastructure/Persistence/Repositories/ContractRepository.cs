using Microsoft.EntityFrameworkCore;
using Retention.Application.Interfaces.Repositories;
using Retention.Core.Entities;

namespace Retention.Infrastructure.Persistence.Repositories;

internal sealed class ContractRepository(RetentionDbContext context) : IContractRepository
{
    public Task<Contract?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken)
    {
        return context.Contracts.AsTracking()
            .SingleOrDefaultAsync(c => c.ContractId == id, cancellationToken);
    }
}
