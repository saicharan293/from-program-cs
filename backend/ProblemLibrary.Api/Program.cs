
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

// Configure MongoDB connection string
builder.Configuration["MongoDbSettings:ConnectionString"] =
    Environment.GetEnvironmentVariable("MONGODB_URI")
    ?? string.Empty;

// Gemini HTTP client
builder.Services.AddHttpClient("Gemini", client =>
{
    client.BaseAddress = new Uri(
        "https://generativelanguage.googleapis.com/"
    );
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

// CORS for local React development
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

var app = builder.Build();

// HTTPS redirection
app.UseHttpsRedirection();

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

// React SPA fallback
app.MapFallbackToFile("index.html");

app.Run();
