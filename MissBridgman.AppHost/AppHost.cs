var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("web", "../MissBridgman.Web/MissBridgman.Web.csproj")
    .WithHttpHealthCheck("/healthz")
    .WithEnvironment("Admin__Password", builder.Configuration["Admin:Password"] ?? string.Empty)
    .WithEnvironment("AzureWebJobsStorage", builder.Configuration["AzureWebJobsStorage"] ?? string.Empty);

builder.Build().Run();
