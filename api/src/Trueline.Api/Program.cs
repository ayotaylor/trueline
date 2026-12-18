using Trueline.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'Default' is missing. Set it with user secrets locally " +
        "(see README) or the ConnectionStrings__Default environment variable.");
}

builder.Services.AddInfrastructure(connectionString);

var app = builder.Build();

app.Run();
