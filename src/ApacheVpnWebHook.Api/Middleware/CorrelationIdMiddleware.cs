namespace ApacheVpnService.Middleware;

public class CorrelationIdMiddleware : IMiddleware
{
    public const string CorrelationIdKey = "CorrelationId";
    public const string CorrelationIdHeader = "X-Correlation-ID";

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var correlationId = Guid.NewGuid().ToString();

        context.Items[CorrelationIdKey] = correlationId;

        await next(context);
    }
}