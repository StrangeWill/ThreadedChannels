namespace ThreadedChannels.Data;

using Microsoft.EntityFrameworkCore;
using ThreadedChannels.Data.Models;

public class ThreadedChannelsContext(DbContextOptions<ThreadedChannelsContext> options) : DbContext(options)
{
    public required DbSet<Organization> Organizations { get; set; }
    public required DbSet<Channel> Channels { get; set; }
    public required DbSet<Subscription> Subscriptions { get; set; }
    public required DbSet<Thread> Threads { get; set; }
    public required DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Channel>(entity =>
        {
            entity.HasOne(c => c.Organization)
                  .WithMany(o => o.Channels)
                  .HasForeignKey(c => c.OrganizationId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(c => c.SlackChannelId);
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasOne(s => s.Organization)
                  .WithMany(o => o.Subscriptions)
                  .HasForeignKey(s => s.OrganizationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Thread>(entity =>
        {
            entity.HasOne(t => t.Organization)
                  .WithMany(o => o.Threads)
                  .HasForeignKey(t => t.OrganizationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasOne(u => u.Organization)
                  .WithMany(o => o.Users)
                  .HasForeignKey(u => u.OrganizationId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(u => u.UserId);
        });
    }
}