using LinkService.Models;
using Microsoft.EntityFrameworkCore;

namespace LinkService.Data;

public class LinkDbContext : DbContext
{
    public LinkDbContext(DbContextOptions<LinkDbContext> options) : base(options) { }

    public DbSet<Link> Links => Set<Link>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        var e = b.Entity<Link>();

        e.HasKey(x => x.Id);

        e.Property(x => x.ShortCode)
            .IsRequired()
            .HasMaxLength(32);

        e.HasIndex(x => x.ShortCode).IsUnique();

        e.Property(x => x.TargetUrl)
            .IsRequired()
            .HasColumnType("text");

        e.Property(x => x.CreatedAt)
            .IsRequired();
    }
}