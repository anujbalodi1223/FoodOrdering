using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace FoodOrdering.OrderService;

// If Restaurant service is down, return a clean 503 instead of a 500 with a stack trace
public class ServiceUnavailableHandler : IExceptionHandler
{
    private readonly ILogger<ServiceUnavailableHandler> _logger;

    public ServiceUnavailableHandler(ILogger<ServiceUnavailableHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not (HttpRequestException or BrokenCircuitException or TimeoutRejectedException))
            return false;

        _logger.LogWarning(exception, "Restaurant service not reachable");

        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "Ordering is temporarily unavailable",
            Detail = "Please try again in a few seconds."
        }, ct);

        return true;
    }
}
