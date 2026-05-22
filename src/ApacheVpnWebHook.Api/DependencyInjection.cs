using ApacheVpnService.Configurations;
using ApacheVpnService.Extensions;
using ApacheVpnService.Filters;
using ApacheVpnService.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace ApacheVpnService;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<CorrelationIdMiddleware>();
        services.AddScoped<RequestLoggingMiddleware>();
        services.AddControllers()
            .AddNewtonsoftJson();
        services.SetupAndAddSwaggerSettings(configuration);
        services.SetupAndAddValidators();
        services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);
        services.AddOptions<TelegramBotSettings>()
            .BindConfiguration(nameof(TelegramBotSettings))
            .ValidateFluentValidation()
            .ValidateOnStart();
        services.AddScoped<TelegramTokenValidationFilter>();

        return services;
    }
}