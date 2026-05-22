using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace ApacheVpnWebHook.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection SetupAndAddMediatR(this IServiceCollection services)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(
                Assembly.GetExecutingAssembly());
        });

        return services;
    }
}