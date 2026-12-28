
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ProblemLibrary.Api.Configuration;
using ProblemLibrary.Api.Data;
using ProblemLibrary.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Load .env only when running locally in Development
if (builder.Environment.IsDevelopment())
{
    DotNetEnv.Env.Load();
}

// ==========================================
// MongoDB Configuration
// ==========================================
var mongoConnectionString =
    Environment.GetEnvironmentVariable("MONGODB_URI");

if (!string.IsNullOrWhiteSpace(mongoConnectionString))
{
    builder.Configuration["MongoDbSettings:ConnectionString"] =
        mongoConnectionString;
}

// Gemini HTTP client
builder.Services.AddHttpClient("Gemini", client =>
{
    client.BaseAddress = new Uri(
        "https://generativelanguage.googleapis.com/"
    );

    client.Timeout = TimeSpan.FromMinutes(3);
});

// Register API services
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// MongoDB services
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddScoped<ProblemMigrationService>();
builder.Services.AddScoped<GeminiService>();

builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings")
);

builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var settings = serviceProvider
        .GetRequiredService<IOptions<MongoDbSettings>>()
        .Value;

    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(serviceProvider =>
{
    var settings = serviceProvider
        .GetRequiredService<IOptions<MongoDbSettings>>()
        .Value;

    var client = serviceProvider
        .GetRequiredService<IMongoClient>();

    return client.GetDatabase(settings.DatabaseName);
});

// ================================
// CORS for local React development
// ================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ===============================
// Build Application
// ==========================================
var app = builder.Build();

// Serve React static files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// CORS
app.UseCors("ReactFrontend");

// Swagger
if (app.Environment.IsDevelopment() ||
    builder.Configuration.GetValue<bool>("EnableSwagger"))
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// API controllers
app.MapControllers();

// Health Check
app.MapGet("/health", () => Results.Ok("Healthy"));

// ==========================================
// API Fallback - Return 404 for unknown API routes
// ==========================================
app.MapFallback("/api/{**path}", () =>
    Results.NotFound(new { message = "API endpoint not found" })
);

// ==========================================
// React SPA Fallback
// ==========================================
app.MapFallbackToFile("{*path:nonfile}", "index.html");

app.Run();
