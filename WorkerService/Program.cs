using WorkerService;

var builder = Host
    .CreateApplicationBuilder(args)
    .AddServiceDefaults();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();