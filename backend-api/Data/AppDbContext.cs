using BackendApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<Interaction> Interactions => Set<Interaction>();

    public DbSet<KeyTag> KeyTags => Set<KeyTag>();
    public DbSet<ClusterTag> ClusterTags => Set<ClusterTag>();
    public DbSet<RawTag> RawTags => Set<RawTag>();

    public DbSet<PostRawTag> PostRawTags => Set<PostRawTag>();
    public DbSet<PostClusterTag> PostClusterTags => Set<PostClusterTag>();

    public DbSet<UserInterestProfile> UserInterestProfiles => Set<UserInterestProfile>();
    public DbSet<PostTrendingScore> PostTrendingScores => Set<PostTrendingScore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<PostTrendingScore>()
            .HasKey(pts => pts.PostId);

        modelBuilder.Entity<PostTrendingScore>()
            .HasOne(pts => pts.Post)
            .WithOne()
            .HasForeignKey<PostTrendingScore>(pts => pts.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<KeyTag>()
            .HasIndex(k => k.Name)
            .IsUnique();

        modelBuilder.Entity<ClusterTag>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<RawTag>()
            .HasIndex(r => r.Name);

        modelBuilder.Entity<Post>()
            .HasOne(p => p.Owner)
            .WithMany(u => u.Posts)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Interaction>()
            .Property(i => i.InteractionType)
            .HasConversion<int>();

        modelBuilder.Entity<Interaction>()
            .HasOne(i => i.User)
            .WithMany(u => u.Interactions)
            .HasForeignKey(i => i.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Interaction>()
            .HasOne(i => i.Post)
            .WithMany(p => p.Interactions)
            .HasForeignKey(i => i.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ClusterTag>()
            .HasOne(c => c.KeyTag)
            .WithMany(k => k.ClusterTags)
            .HasForeignKey(c => c.KeyTagId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RawTag>()
            .HasOne(r => r.ClusterTag)
            .WithMany(c => c.RawTags)
            .HasForeignKey(r => r.ClusterTagId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<PostRawTag>()
            .HasKey(prt => new { prt.PostId, prt.RawTagId });

        modelBuilder.Entity<PostRawTag>()
            .HasOne(prt => prt.Post)
            .WithMany(p => p.PostRawTags)
            .HasForeignKey(prt => prt.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PostRawTag>()
            .HasOne(prt => prt.RawTag)
            .WithMany(r => r.PostRawTags)
            .HasForeignKey(prt => prt.RawTagId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PostClusterTag>()
            .HasKey(pct => new { pct.PostId, pct.ClusterTagId });

        modelBuilder.Entity<PostClusterTag>()
            .HasOne(pct => pct.Post)
            .WithMany(p => p.PostClusterTags)
            .HasForeignKey(pct => pct.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PostClusterTag>()
            .HasOne(pct => pct.ClusterTag)
            .WithMany(c => c.PostClusterTags)
            .HasForeignKey(pct => pct.ClusterTagId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserInterestProfile>()
            .HasIndex(uip => new { uip.UserId, uip.ClusterTagId })
            .IsUnique();

        modelBuilder.Entity<UserInterestProfile>()
            .HasOne(uip => uip.User)
            .WithMany(u => u.InterestProfiles)
            .HasForeignKey(uip => uip.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserInterestProfile>()
            .HasOne(uip => uip.ClusterTag)
            .WithMany(c => c.UserInterestProfiles)
            .HasForeignKey(uip => uip.ClusterTagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}