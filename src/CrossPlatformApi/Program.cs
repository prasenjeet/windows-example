using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    message = "Hello from .NET running in a container!",
    machineName = Environment.MachineName,
    osDescription = RuntimeInformation.OSDescription,
    osArchitecture = RuntimeInformation.OSArchitecture.ToString(),
    processArchitecture = RuntimeInformation.ProcessArchitecture.ToString(),
    isWindows = OperatingSystem.IsWindows(),
    isLinux = OperatingSystem.IsLinux(),
    dotnetVersion = RuntimeInformation.FrameworkDescription,
    utcTime = DateTimeOffset.UtcNow
}));

app.MapGet("/api/info", () => Results.Ok(new
{
    environment = app.Environment.EnvironmentName,
    contentRoot = app.Environment.ContentRootPath,
    processorCount = Environment.ProcessorCount
}));

app.MapHealthChecks("/health");

app.Run();
