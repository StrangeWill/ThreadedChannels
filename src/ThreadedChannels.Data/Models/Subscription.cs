using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreadedChannels.Data.Models;

public class Subscription
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }
    [ForeignKey("Organization")]
    public Guid OrganizationId { get; set; }
    [ForeignKey("User")]
    public Guid? UserId { get; set; }
    public virtual User? User { get; set; }
    public virtual Organization Organization { get; set; } = null!;
    public bool Active { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime EndDate { get; set; } = DateTime.UtcNow.AddMonths(1);
    public long ThreadCount { get; set; } = 0;
    public long ChannelCount { get; set; } = 0;
    public SubscriptionLevel Level { get; set; } = SubscriptionLevel.Free;

    public string GetSubscriptionLevelName()
    {
        return Level switch
        {
            SubscriptionLevel.Free => "Free",
            SubscriptionLevel.Community => "Community",
            SubscriptionLevel.Pro => "Pro",
            SubscriptionLevel.Comped => "Unlimited",
            _ => "Unknown"
        };
    }

    public Dictionary<SubscriptionLevel, SubscriptionLimit> SubscriptionLimits { get; } = new()
    {
        { SubscriptionLevel.Free, new SubscriptionLimit(20, 2) },
        { SubscriptionLevel.Community, new SubscriptionLimit(100, 5) },
        { SubscriptionLevel.Pro, new SubscriptionLimit(500, 25) },
        { SubscriptionLevel.Comped, new SubscriptionLimit(long.MaxValue, long.MaxValue) },
    };

    public SubscriptionLimit GetSubscriptionLimit()
    {
        return SubscriptionLimits[Level];
    }

    public SubscriptionLimitStrings GetSubscriptionLimitStrings()
    {
        var limit = GetSubscriptionLimit();
        return new SubscriptionLimitStrings(
            limit.Threads == long.MaxValue ? "Unlimited" : limit.Threads.ToString(),
            limit.Channels == long.MaxValue ? "Unlimited" : limit.Channels.ToString()
        );
    }
}

public enum SubscriptionLevel
{
    Free = 0,
    Community = 1,
    Pro = 2,

    // Unlimited for free
    Comped = 1000,
}

public record SubscriptionLimit(long Threads, long Channels);
public record SubscriptionLimitStrings(string Threads, string Channels);