using System.Diagnostics;
using Serilog.Context;

namespace ApacheVpnService.Middleware;

public class RequestLoggingMiddleware : IMiddleware
{
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger) => _logger = logger;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var correlationId = context.Items[CorrelationIdMiddleware.CorrelationIdKey]?.ToString() 
                            ?? "unknown";

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            LogRequest(context);

            var sw = Stopwatch.StartNew();
            try
            {
                await next(context);
            }
            finally
            {
                sw.Stop();
                LogResponse(context, sw.ElapsedMilliseconds);
            }
        }
    }

    private void LogRequest(HttpContext context)
    {
        _logger.LogInformation(
            "HTTP {RequestMethod} {RequestPath}{RequestQueryString} started",
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString);
    }

    private void LogResponse(HttpContext context, long elapsedMs)
    {
        var level = context.Response.StatusCode >= 500
            ? LogLevel.Error
            : context.Response.StatusCode >= 400
                ? LogLevel.Warning
                : LogLevel.Information;

        _logger.Log(level,
            "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {ElapsedMs}ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            elapsedMs);
    }
}