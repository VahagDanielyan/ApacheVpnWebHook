using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ApacheVpnService.Filters;

public sealed class TelegramTokenValidationFilter(
    IConfiguration configuration,
    ILogger<TelegramTokenValidationFilter> logger) : IAsyncActionFilter
{
    private const string HeaderName = "X-Telegram-Bot-Api-Secret-Token";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var httpContext = context.HttpContext;
        var path = httpContext.Request.Path;

        if (!httpContext.Request.Headers.TryGetValue(HeaderName, out var extractedToken))
        {
            logger.LogWarning("Telegram webhook request to {RequestPath} rejected: Missing security header '{SecretHeaderName}'.", 
                path, HeaderName);
            context.Result = new UnauthorizedResult();
            return;
        }

        var expectedToken = configuration["TelegramBotSettings:SecretToken"];

        if (string.IsNullOrEmpty(expectedToken))
        {
            logger.LogError("Telegram webhook validation failed: 'TelegramBotSettings:SecretToken' is not configured in application settings.");
            context.Result = new UnauthorizedResult();
            return;
        }

        if (!string.Equals(expectedToken, extractedToken))
        {
            logger.LogWarning("Telegram webhook request to {RequestPath} rejected: Token mismatch.", path);
            context.Result = new UnauthorizedResult();
            return;
        }

        logger.LogDebug("Telegram secret token validated successfully for path {RequestPath}.", path);

        await next();
    }
}