namespace LinkService.Features.Links.Create;

public record Request(string TargetUrl, DateTimeOffset? ExpiresAt);
