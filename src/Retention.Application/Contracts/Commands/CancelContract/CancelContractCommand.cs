using MediatR;

namespace Retention.Application.Contracts.Commands.CancelContract;

public sealed record CancelContractCommand(Guid Id) : IRequest<CancelContractResult>;

public enum CancelContractResult
{
    Cancelled,
    NotFound,
    NotActive
}
