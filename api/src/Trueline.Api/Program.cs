using System.Reflection;
using Trueline.Api.Cors;
using Trueline.Api.Health;
using Trueline.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// At build time the OpenAPI generator starts this app (as GetDocument.Insider) only to read its
// endpoints. It has no configuration and never touches the database, so the connection string
// isn't required then.
var isGeneratingOpenApi = Assembly.GetEntryAssembly()?.GetName().Name == "GetDocument.Insider";

var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    if (!isGeneratingOpenApi)
    {
        throw new InvalidOperationException(
            "Connection string 'Default' is missing. Set it with user secrets locally " +
            "(see README) or the ConnectionStrings__Default environment variable.");
    }

    connectionString = "Host=unused";
}

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddHealth();
builder.Services.AddAppCors(builder.Configuration);
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = "Trueline API";
    document.Info.Version = "v1";
    return Task.CompletedTask;
}));

var app = builder.Build();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthEndpoints();

app.Run();
