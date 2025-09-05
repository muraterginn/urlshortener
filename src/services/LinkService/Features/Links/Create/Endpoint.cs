using LinkService.Data;
using LinkService.Models;
using Microsoft.EntityFrameworkCore;

namespace LinkService.Features.Links.Create;

public static class Endpoint
{
    public static void Map(IEndpointRouteBuilder group)
    {
        group.MapPost("/", async (Request req, LinkDbContext db) =>
        {
            if (string.IsNullOrWhiteSpace(req.TargetUrl) ||
                !Uri.TryCreate(req.TargetUrl, UriKind.Absolute, out _))
                return Results.BadRequest(new { error = "" });

            var link = new Link
            {
                Id = Guid.NewGuid(),
                ShortCode = Generate(7),
                TargetUrl = req.TargetUrl,
                CreatedAt = DateTimeOffset.UtcNow,
                ExpiresAt = req.ExpiresAt,
                IsActive = true
            };

            db.Links.Add(link);
            await db.SaveChangesAsync();

            return Results.Created($"/api/links/{link.ShortCode}", new
            {
                link.ShortCode,
                link.TargetUrl,
                link.CreatedAt,
                link.ExpiresAt
            });
        })
        .WithName("CreateLink");
    }
    private static string Generate(int len)
    {
        const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var r = Random.Shared;
        return new string(Enumerable.Range(0, len).Select(_ => chars[r.Next(chars.Length)]).ToArray());
    }
}
