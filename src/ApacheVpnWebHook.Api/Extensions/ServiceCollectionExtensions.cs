using ApacheVpnService.Configurations;
using FluentValidation;

namespace ApacheVpnService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection SetupAndAddSwaggerSettings(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSwaggerGen(options => { options.EnableAnnotations(); });

        services.AddOptions<SwaggerSettings>()
            .Bind(configuration.GetSection(nameof(SwaggerSettings)))
            .ValidateFluentValidation()
            .ValidateOnStart();

        return services;
    }

    public static IServiceCollection SetupAndAddValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(
            typeof(DependencyInjection).Assembly,
            ServiceLifetime.Singleton);

        return services;
    }
}