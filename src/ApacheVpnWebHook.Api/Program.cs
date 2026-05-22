using ApacheVpnService.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, config) =>
    config.ReadFrom.Configuration(ctx.Configuration)
        .Enrich.FromLogContext());

builder.AddServices();

var app = builder.Build();

app.ConfigurePipeline();

await app.RunAsync();