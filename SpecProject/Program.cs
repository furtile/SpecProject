using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SpecProject.Application.Interfaces;
using SpecProject.Application.Services;
using SpecProject.Infrastructure.Data;
using SpecProject.Infrastructure.Repositories;
using SpecProject.Presentation.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=releasecall.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddScoped<IReleaseCallRepository, ReleaseCallRepository>();
builder.Services.AddScoped<ReleaseCallService>();
builder.Services.AddSingleton<ReleaseCallCreateValidator>();
builder.Services.AddSingleton<ReleaseCallUpdateValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILoggerFactory>()
        .CreateLogger("RequestLogging");
    logger.LogInformation("Handling {Method} {Path}", context.Request.Method, context.Request.Path);
    await next();
    logger.LogInformation("Completed {Method} {Path} with {StatusCode}", context.Request.Method, context.Request.Path, context.Response.StatusCode);
});

app.UseHttpsRedirection();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        dbContext.Database.EnsureCreated();
    }
    catch (SqliteException ex) when (ex.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
    {
        // Allow parallel test hosts to race on first-time table creation.
    }
}

app.Run();

public partial class Program;
