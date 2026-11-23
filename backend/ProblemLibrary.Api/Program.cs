using Microsoft.EntityFrameworkCore;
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

// Map MongoDB environment variable to your settings
builder.Configuration["MongoDbSettings:ConnectionString"] =
    Environment.GetEnvironmentVariable("MONGODB_URI")
    ?? string.Empty;

builder.Services.AddHttpClient("Gemini", client =>
{
    client.BaseAddress = new Uri(
        "https://generativelanguage.googleapis.com/"
    );
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
//);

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

    var client = serviceProvider.GetRequiredService<IMongoClient>();

    return client.GetDatabase(settings.DatabaseName);
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
}); ;

var app = builder.Build();

builder.Configuration.AddEnvironmentVariables();

builder.Configuration["MongoDbSettings:ConnectionString"] =
    Environment.GetEnvironmentVariable("MONGODB_URI");

builder.Configuration["GeminiApiKey"] =
    Environment.GetEnvironmentVariable("GEMINI_API_KEY");

app.UseCors("ReactFrontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() ||
    builder.Configuration.GetValue<bool>("EnableSwagger"))
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
