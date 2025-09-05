using LinkService.Features.Links.Create;
using LinkService.Features.Links.GetByCode;
using LinkService.Features.Links.Redirect;

namespace LinkService.Features.Links;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapLinksEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/links");

        Create.Endpoint.Map(group);
        GetByCode.Endpoint.Map(group);
        Redirect.Endpoint.Map(app);

        return app;
    }
}
