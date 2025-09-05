namespace LinkService.Models
{
    public class Link
    {
        public Guid Id { get; set; }
        public string ShortCode { get; set; } = default!;
        public string TargetUrl { get; set; } = default!;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? ExpiresAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
