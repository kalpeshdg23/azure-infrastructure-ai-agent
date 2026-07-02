using Azure.Monitor.OpenTelemetry.Exporter;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services.AddOpenTelemetry()
    .UseFunctionsWorkerDefaults()
    .UseAzureMonitorExporter();

builder.Services.AddHttpClient();

builder.Services.AddSingleton<TerraformGenerator>();
builder.Services.AddSingleton<GitService>();
builder.Services.AddSingleton<AzureDevOpsService>();
builder.Services.AddSingleton<AzureResourceService>();
builder.Services.AddSingleton<DeploymentStore>();

builder.Build().Run();
