using LinkService.Data;
using Microsoft.EntityFrameworkCore;

namespace LinkService.Features.Links.Redirect;

public static class Endpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/r/{code}", async (string code, LinkDbContext db, IHttpClientFactory http, HttpRequest req) =>
        {
            var link = await db.Links.FirstOrDefaultAsync(x => x.ShortCode == code && x.IsActive);
            if (link is null) return Results.NotFound();
            if (link.ExpiresAt.HasValue && link.ExpiresAt < DateTimeOffset.UtcNow)
                return Results.NotFound();

            _ = Task.Run(async () =>
            {
                try
                {
                    var client = http.CreateClient("analytics");
                    var referrer = req.Headers["Referer"].ToString();
                    var ua = req.Headers["User-Agent"].ToString();

                    await client.PostAsJsonAsync("/api/clicks", new
                    {
                        shortCode = code,
                        referrer = referrer,
                        userAgent = ua,
                        ipHash = req.HttpContext.Connection.RemoteIpAddress?.ToString()
                    });
                }
                catch {}
            });

            return Results.Redirect(link.TargetUrl, false);
        });
    }
}
