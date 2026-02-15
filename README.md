# Logging Examples

A minimal .NET Aspire sample that routes Serilog output through `Microsoft.Extensions.Logging` so it can be collected by OpenTelemetry.

## Projects

- **LoggingExamples.AppHost**: Aspire app host that wires up the worker service.
- **WorkerService**: Background worker configured with Serilog and service defaults.
- **ServiceDefaults**: Shared defaults for service discovery, health checks, and OpenTelemetry setup.

## Prerequisites

- .NET 10 SDK
- .NET Aspire workload
- Aspire CLI (optional)

## Run locally

```bash
dotnet run --project LoggingExamples.AppHost
```

or with the Aspire CLI:
```bash
aspire run
```

