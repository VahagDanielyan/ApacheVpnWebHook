using System.Reflection;
using ApacheVpnWebHook.Application.BackgroundServices;
using ApacheVpnWebHook.Application.Extensions;
using ApacheVpnWebHook.Application.Interfaces;
using ApacheVpnWebHook.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ApacheVpnWebHook.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.SetupAndAddMediatR();
        services.AddSingleton<ITelegramUpdateQueue, TelegramUpdateQueue>();
        services.AddHostedService<TelegramUpdateBackgroundService>();
        services.AddScoped<ITelegramUpdateDispatcher, TelegramUpdateDispatcher>();

        return services;
    }
}