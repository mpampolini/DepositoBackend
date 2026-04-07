using DepositoBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// 1. Get the connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// Validate the connection string is configured
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");
}

// 2. Configure MySQL Context
builder.Services.AddDbContext<DepositoContext>(options =>
    options.UseMySQL(connectionString));

// Add services to the container.

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

var serviceMode = (builder.Configuration["ServiceMode"] ?? "all").Trim().ToLowerInvariant();
if (serviceMode is "catalog" or "inventory")
{
    builder.Services.Configure<MvcOptions>(options =>
    {
        options.Conventions.Add(new ServiceModeControllerConvention(serviceMode));
    });
}
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

// Registers the Swagger generator
builder.Services.AddEndpointsApiExplorer(); // Required for Minimal APIs and better exploration
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    var configuredOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>()
        ?.Where(origin => !string.IsNullOrWhiteSpace(origin))
        .ToArray();

    var allowedOrigins = (configuredOrigins is { Length: > 0 }
            ? configuredOrigins
            : ["http://localhost:5173", "http://localhost:5175", "http://localhost"])!;

    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

await InitializeDatabaseAsync(app);

app.UseCors("AllowReactApp");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Serves the JSON endpoint (e.g., /swagger/v1/swagger.json)
    app.UseSwaggerUI(); // Serves the interactive UI (at /swagger)
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task InitializeDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitialization");
    var dbContext = scope.ServiceProvider.GetRequiredService<DepositoContext>();

    const int maxRetries = 10;
    var delay = TimeSpan.FromSeconds(5);

    for (var attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

            if (pendingMigrations.Any())
            {
                logger.LogInformation("Applying {Count} pending migration(s).", pendingMigrations.Count());
                await dbContext.Database.MigrateAsync();
            }
            else
            {
                // For projects scaffolded from an existing database without EF migrations.
                await dbContext.Database.EnsureCreatedAsync();
            }

            logger.LogInformation("Database initialization completed successfully.");
            return;
        }
        catch (Exception ex) when (attempt < maxRetries)
        {
            logger.LogWarning(ex, "Database initialization attempt {Attempt}/{MaxRetries} failed. Retrying in {DelaySeconds}s.", attempt, maxRetries, delay.TotalSeconds);
            await Task.Delay(delay);
        }
    }

    throw new InvalidOperationException("Database initialization failed after multiple retries.");
}

sealed class ServiceModeControllerConvention(string mode) : IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        var name = controller.ControllerName;

        var keep = mode switch
        {
            "catalog" => name.Equals("Products", StringComparison.OrdinalIgnoreCase),
            "inventory" => name.Equals("StockMovements", StringComparison.OrdinalIgnoreCase),
            _ => true,
        };

        if (!keep)
        {
            controller.Actions.Clear();
        }
    }
}
