using Microsoft.EntityFrameworkCore;
using PointCommerce.API.Middleware;
using PointCommerce.Engine.Extensions;
using PointCommerce.Infrastructure.Extensions;
using PointCommerce.Persistence.Data;
using PointCommerce.Persistence.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Persistence layer
builder.Services.AddPersistence(builder.Configuration);

// Add Infrastructure layer
builder.Services.AddInfrastructure(builder.Configuration);

// Add Engine layer
builder.Services.AddEngine(builder.Configuration);

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();

// Global exception handling
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Tenant resolution middleware (must be before controllers)
app.UseMiddleware<TenantResolutionMiddleware>();

app.UseAuthorization();

app.MapControllers();

// Ensure database is created (for development)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        dbContext.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Error ensuring database is created");
    }
}

Log.Information("PointCommerce API starting...");

app.Run();
