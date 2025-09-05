using AnalyticsService.Features.Analytics.RecordClick;
using AnalyticsService.Features.Analytics.GetSummary;

namespace AnalyticsService.Features.Analytics;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapAnalyticsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api");

        RecordClick.Endpoint.Map(group);  // POST /api/clicks
        GetSummary.Endpoint.Map(group);   // GET  /api/analytics/{code}/summary

        return app;
    }
}
