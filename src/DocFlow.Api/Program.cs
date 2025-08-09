using Hangfire;
using Hangfire.SQLite;
using Microsoft.EntityFrameworkCore;
using DocFlow.Infrastructure.EF; // Adjust namespace if needed

var builder = WebApplication.CreateBuilder(args);

// --- Database ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=docflow.db"));

// --- Hangfire ---
builder.Services.AddHangfire(config =>
{
    config.UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseSQLiteStorage("Data Source=hangfire.db;");
});

builder.Services.AddHangfireServer();

// --- Swagger ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- Controllers ---
builder.Services.AddControllers();

var app = builder.Build();

// --- Swagger Middleware ---
app.UseSwagger();
app.UseSwaggerUI();

// --- Hangfire Dashboard ---
app.UseHangfireDashboard();

// --- Routing & Controllers ---
app.MapControllers();

// --- Example Recurring Job ---
RecurringJob.AddOrUpdate(
    "check-documents",
    () => Console.WriteLine($"Checking documents at {DateTime.Now}"),
    Cron.Minutely
);

app.Run();
