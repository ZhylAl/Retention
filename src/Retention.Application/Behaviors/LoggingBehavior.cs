using System.Diagnostics;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Retention.Application.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse>(
    ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        logger.LogDebug("Starting {RequestName}", requestName);
        var timer = Stopwatch.StartNew();

        try
        {
            var response = await next();
            logger.LogInformation("Completed {RequestName} in {ElapsedMs} ms", requestName, timer.ElapsedMilliseconds);
            return response;
        }
        catch (ValidationException)
        {
            logger.LogWarning("Validation failed for {RequestName} after {ElapsedMs} ms", requestName, timer.ElapsedMilliseconds);
            throw;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogInformation("Cancelled {RequestName} after {ElapsedMs} ms", requestName, timer.ElapsedMilliseconds);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError("{RequestName} failed with {ErrorType} after {ElapsedMs} ms",
                requestName, exception.GetType().Name, timer.ElapsedMilliseconds);
            throw;
        }
    }
}
