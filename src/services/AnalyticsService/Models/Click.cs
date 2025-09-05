namespace AnalyticsService.Models;

public class Click
{
    public long Id { get; set; }
    public string ShortCode { get; set; } = default!;
    public DateTimeOffset ClickedAt { get; set; }
    public string? Referrer { get; set; }
    public string? UserAgent { get; set; }
    public string? IpHash { get; set; }
}
