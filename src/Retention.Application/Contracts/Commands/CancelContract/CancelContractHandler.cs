using MediatR;
using Retention.Application.Interfaces;
using Retention.Application.Interfaces.Repositories;

namespace Retention.Application.Contracts.Commands.CancelContract;

public sealed class CancelContractHandler(IContractRepository repository, IRetentionDbContext context)
    : IRequestHandler<CancelContractCommand, CancelContractResult>
{
    public async Task<CancelContractResult> Handle(CancelContractCommand request, CancellationToken cancellationToken)
    {
        var contract = await repository.GetByIdForUpdateAsync(request.Id, cancellationToken);
        if (contract is null)
            return CancelContractResult.NotFound;

        if (!contract.TryCancel(DateOnly.FromDateTime(DateTime.UtcNow)))
            return CancelContractResult.NotActive;

        // PostgreSQL refreshes the customer's status in the same transaction.
        await context.SaveChangesAsync(cancellationToken);
        return CancelContractResult.Cancelled;
    }
}
