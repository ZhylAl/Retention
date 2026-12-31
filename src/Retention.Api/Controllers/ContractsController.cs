using MediatR;
using Microsoft.AspNetCore.Mvc;
using Retention.Application.Contracts.Commands.CancelContract;

namespace Retention.Api.Controllers;

[ApiController]
[Route("api/contracts")]
public sealed class ContractsController(ISender sender) : ControllerBase
{
    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CancelContractCommand(id), cancellationToken);
        return result switch
        {
            CancelContractResult.Cancelled => NoContent(),
            CancelContractResult.NotFound => NotFound(),
            CancelContractResult.NotActive => Problem(
                statusCode: StatusCodes.Status409Conflict,
                detail: "Only an active contract within its service period can be cancelled."),
            _ => throw new InvalidOperationException("Unknown cancellation result.")
        };
    }
}
