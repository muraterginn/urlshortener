using AnalyticsService.Data;
using Microsoft.EntityFrameworkCore;

namespace AnalyticsService.Features.Analytics.GetSummary;

public static class Endpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/analytics/{code}/summary", async (
            string code,
            DateTimeOffset? from,
            DateTimeOffset? to,
            AnalyticsDbContext db) =>
        {
            var start = from ?? DateTimeOffset.UtcNow.AddDays(-7);
            var end = to ?? DateTimeOffset.UtcNow;

            var byDay = await db.Clicks
                .Where(x => x.ShortCode == code && x.ClickedAt >= start && x.ClickedAt <= end)
                .GroupBy(x => x.ClickedAt.Date)
                .Select(g => new { day = g.Key, count = g.Count() })
                .OrderBy(x => x.day)
                .ToListAsync();

            return Results.Ok(new
            {
                shortCode = code,
                total = byDay.Sum(x => x.count),
                from = start,
                to = end,
                byDay
            });
        })
        .WithName("GetAnalyticsSummary");
    }
}
