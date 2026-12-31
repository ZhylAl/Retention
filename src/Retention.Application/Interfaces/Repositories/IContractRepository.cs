using Retention.Core.Entities;

namespace Retention.Application.Interfaces.Repositories;

public interface IContractRepository
{
    Task<Contract?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken);
}
