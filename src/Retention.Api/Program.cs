using Retention.Api.Exceptions;
using Retention.Api.Services;
using Retention.Application;
using Retention.Infrastructure;
using Retention.Infrastructure.Persistence;
using Scalar.AspNetCore;

var databaseCommand = args is ["--migrate"] or ["--seed"];
var builder = WebApplication.CreateBuilder(databaseCommand ? [] : args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true)
    .AddEnvironmentVariables();
if (!databaseCommand && args.Length > 0)
    builder.Configuration.AddCommandLine(args);

var connectionString = builder.Configuration.GetConnectionString("Retention");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Set ConnectionStrings:Retention in the API configuration.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddHostedService<CustomerStatusWorker>();

await using var app = builder.Build();

// Schema changes and sample data are opt-in, never part of normal API startup.
if (databaseCommand)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<RetentionDbContext>();
    await DatabaseSetup.RunAsync(db, seed: args[0] == "--seed");
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();
