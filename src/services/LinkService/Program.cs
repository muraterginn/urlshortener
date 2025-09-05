using LinkService.Data;
using LinkService.Features.Links;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LinkDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddHttpClient("analytics", c =>
    c.BaseAddress = new Uri(builder.Configuration["Analytics:BaseUrl"]!));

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

app.MapLinksEndpoints();

using (var scope = app.Services.CreateScope())
    await MigrateWithRetry<LinkDbContext>(scope.ServiceProvider);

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
