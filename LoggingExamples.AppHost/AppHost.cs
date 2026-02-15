using Projects;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<WorkerService>("worker");

builder.Build().Run();