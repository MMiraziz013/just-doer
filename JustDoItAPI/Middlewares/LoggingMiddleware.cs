namespace JustDoItAPI.Middlewares;

public class LoggingMiddleware(ILogger<LoggingMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var request = context.Request;
        logger.LogInformation("-> Incoming request: {method} {path}", request.Method, request.Path);

        var start = DateTime.UtcNow;

        try
        {
            await next(context);
            var duration = DateTime.UtcNow - start;
            logger.LogInformation("<- Outgoing response: {statusCode} in {duration}ms",
                context.Response.StatusCode, duration.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            var duration = DateTime.UtcNow - start;
            logger.LogError(ex, "!! Exception while processing {method} {path} after {duration}ms",
                request.Method, request.Path, duration.TotalMilliseconds);
            throw;
        }
    }
}