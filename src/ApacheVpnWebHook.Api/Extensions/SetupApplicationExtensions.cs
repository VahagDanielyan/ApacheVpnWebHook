using ApacheVpnService.Configurations;
using ApacheVpnWebHook.Infrastructure;
using ApacheVpnService.Persistence;
using ApacheVpnWebHook.Application;
using Microsoft.Extensions.Options;

namespace ApacheVpnService.Extensions;

public static class SetupApplicationExtensions
{
    public static WebApplicationBuilder AddServices(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddApplication()
            .AddInfrastructure()
            .AddPersistence()
            .AddApi(builder.Configuration);

        return builder;
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app.UseCorrelationId();
        app.UseRequestLogging();
    
        if (app.Environment.IsDevelopment())
        {
            app.UseSwaggerIfEnabled();
        }

        app.MapControllers();

        return app;
    }

    private static void UseSwaggerIfEnabled(this WebApplication app)
    {
        var swaggerSettings = app.Services
            .GetRequiredService<IOptions<SwaggerSettings>>()
            .Value;

        if (!swaggerSettings.IsEnabled) return;

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint(swaggerSettings.Endpoint, swaggerSettings.Title);
            c.RoutePrefix = swaggerSettings.RoutePrefix;
        });
    }
}