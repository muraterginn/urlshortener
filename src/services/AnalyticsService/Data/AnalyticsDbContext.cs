using AnalyticsService.Models;
using Microsoft.EntityFrameworkCore;

namespace AnalyticsService.Data;

public class AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : DbContext(options)
{
    public DbSet<Click> Clicks => Set<Click>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        var e = b.Entity<Click>();

        e.HasKey(x => x.Id);

        e.Property(x => x.ShortCode)
            .IsRequired()
            .HasMaxLength(64);
        e.HasIndex(x => x.ShortCode);

        e.Property(x => x.ClickedAt).IsRequired();
        e.HasIndex(x => x.ClickedAt);

        e.Property(x => x.Referrer).HasColumnType("text");
        e.Property(x => x.UserAgent).HasColumnType("text");
        e.Property(x => x.IpHash).HasMaxLength(128);
    }
}
