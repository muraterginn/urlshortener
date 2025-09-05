using LinkService.Data;
using Microsoft.EntityFrameworkCore;

namespace LinkService.Features.Links.GetByCode;

public static class Endpoint
{
    public static void Map(IEndpointRouteBuilder group)
    {
        group.MapGet("/{code}", async (string code, LinkService.Data.LinkDbContext db) =>
        {
            var link = await db.Links.AsNoTracking().FirstOrDefaultAsync(x => x.ShortCode == code);
            return link is null ? Results.NotFound() : Results.Ok(link);
        })
        .WithName("GetLinkByCode");
    }
}
