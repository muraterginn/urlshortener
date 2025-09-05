using AnalyticsService.Data;
using AnalyticsService.Models;

namespace AnalyticsService.Features.Analytics.RecordClick;

public static class Endpoint
{
    public record ClickIn(string ShortCode, string? Referrer, string? UserAgent, string? IpHash);

    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/clicks", async (ClickIn e, AnalyticsDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(e.ShortCode))
                return Results.BadRequest(new { error = "shortCode zorunludur." });

            db.Clicks.Add(new Click
            {
                ShortCode = e.ShortCode,
                ClickedAt = DateTimeOffset.UtcNow,
                Referrer = e.Referrer,
                UserAgent = e.UserAgent,
                IpHash = e.IpHash
            });

            await db.SaveChangesAsync();
            return Results.Accepted();
        })
        .WithName("RecordClick");
    }
}
