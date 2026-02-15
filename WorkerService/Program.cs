using Serilog;
using WorkerService;

var builder = Host
    .CreateApplicationBuilder(args)
    .AddServiceDefaults();

builder.Services.AddHostedService<Worker>();
builder.Services.AddSerilog(configuration =>
{
    configuration.Enrich.FromLogContext();
}, writeToProviders: true);

var host = builder.Build();
host.Run();
