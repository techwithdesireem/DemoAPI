using DemoAPI.Features.Products;
using DemoAPI.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register database context
builder.Services.AddSingleton<ProductContext>();

// Register repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();

var app = builder.Build();

// Initialize database BEFORE configuring the HTTP pipeline
var logger = app.Services.GetRequiredService<ILogger<Program>>();
try
{
    var connectionString = app.Configuration.GetConnectionString("ProductContext");
    if (!string.IsNullOrEmpty(connectionString))
    {
        logger.LogInformation("Starting database initialization...");
        await DatabaseInitializer.InitializeAsync(connectionString);
        logger.LogInformation("Database initialization completed successfully.");
    }
    else
    {
        logger.LogWarning("No ProductContext connection string found.");
    }
}
catch (Exception ex)
{
    logger.LogError(ex, "Database initialization failed: {Message}", ex.Message);
    throw; // Stop application startup if database initialization fails
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
