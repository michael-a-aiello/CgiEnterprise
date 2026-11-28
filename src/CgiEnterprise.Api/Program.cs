using CgiEnterprise.Application;
using CgiEnterprise.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ASP.NET only auto-loads appsettings.Development.json. Load the Git-ignored local file too (holds the DB password).
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Development.local.json", optional: true, reloadOnChange: true);
}

// Replace the default logger with Serilog. Sinks and levels come from appsettings.json.
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// Add services to the container.

builder.Services.AddControllers();
// Swagger UI and the OpenAPI JSON document (Swashbuckle).
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Standard JSON error bodies (RFC 9457) for unhandled exceptions and error status codes.
builder.Services.AddProblemDetails();

// Use Cases (Application layer).
builder.Services.AddApplication();
// SQL Server via EF Core. Connection string comes from configuration.
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// One line per request (method, path, status, timing) via Serilog.
app.UseSerilogRequestLogging();

// Turn unhandled exceptions into a Problem Details response and log them.
app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
