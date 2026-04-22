using Microsoft.EntityFrameworkCore;
using ClinicalControlTower.Data;
using ClinicalControlTower.Services;
using ClinicalControlTower.Hubs;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/clinical-control-tower-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Clinical Control Tower API", 
        Version = "v1",
        Description = "AI-powered clinical supply chain management platform"
    });
});

// Database configuration
builder.Services.AddDbContext<ClinicalControlTowerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") ?? 
        "Server=(localdb)\\mssqllocaldb;Database=ClinicalControlTower;Trusted_Connection=true;MultipleActiveResultSets=true"));

// Register services
builder.Services.AddScoped<ISupplyChainAnalyticsService, SupplyChainAnalyticsService>();
builder.Services.AddScoped<IRealTimeTrackingService, RealTimeTrackingService>();
builder.Services.AddScoped<ISupplyChainNotificationService, SupplyChainNotificationService>();

// SignalR for real-time updates
builder.Services.AddSignalR();

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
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
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Clinical Control Tower API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();
app.MapHub<SupplyChainHub>("/supplychainhub");

// Health check endpoint
app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow });

try
{
    Log.Information("Starting Clinical Control Tower Platform");
    
    // Ensure database is created and seed sample data in development
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ClinicalControlTowerContext>();
        
        try
        {
            await context.Database.EnsureCreatedAsync();
            
            if (app.Environment.IsDevelopment())
            {
                await SampleDataSeeder.SeedAsync(context);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error creating database or seeding data");
            // Continue without seeding if there's an issue
        }
    }
    
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}