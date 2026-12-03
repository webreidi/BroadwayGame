#:sdk Aspire.AppHost.Sdk@17.0.0
#:property AspireUseCliBundle=true
#:property TargetFramework=net11.0

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject("broadwaygame", Path.Combine("BroadwayGame", "BroadwayGame.csproj"))
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithHttpsEndpoint()
    .WithHttpEndpoint()
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health");

builder.Build().Run();