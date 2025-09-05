using AnalyticsService.Data;
using AnalyticsService.Features.Analytics;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AnalyticsDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment() ||
    string.Equals(Environment.GetEnvironmentVariable("ENABLE_SWAGGER"), "true", StringComparison.OrdinalIgnoreCase))
{
    app.UseSwagger();
    app.UseSwaggerUI();
    //app.UseHttpsRedirection();
}

app.MapAnalyticsEndpoints();

using (var scope = app.Services.CreateScope())
    await MigrateWithRetry<AnalyticsDbContext>(scope.ServiceProvider);

app.Run();

async Task MigrateWithRetry<TDb>(IServiceProvider sp) where TDb : DbContext
{
    var logger = sp.GetRequiredService<ILogger<TDb>>();
    const int max = 5;
    for (var i = 1; i <= max; i++)
    {
        try
        {
            var db = sp.GetRequiredService<TDb>();
            await db.Database.MigrateAsync();
            return;
        }
        catch (Exception ex) when (i < max)
        {
            logger.LogWarning(ex, "Trying DB migrate..");
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
    await sp.GetRequiredService<TDb>().Database.MigrateAsync();
}
