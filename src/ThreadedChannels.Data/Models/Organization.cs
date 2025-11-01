namespace ThreadedChannels.Data.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Organization
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int ServiceLevel { get; set; } = 0;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; } = false;

    [Range(1, 31)]
    public int? BillingCycleResetDay { get; set; }

    public string BotToken { get; set; } = null!;

    public string BotUserId { get; set; } = null!;

    public string BotScope { get; set; } = null!;

    public string AppId { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public string UserToken { get; set; } = null!;

    public string UserScope { get; set; } = null!;

    public string SlackTeamId { get; set; } = null!;

    public bool Active { get; set; } = false;

    public virtual ICollection<Channel> Channels { get; set; } = [];

    public virtual ICollection<Subscription> Subscriptions { get; set; } = [];

    public virtual ICollection<Thread> Threads { get; set; } = [];

    public bool AllowUsersToLockChannels { get; set; } = false;

    public virtual List<User> Users { get; set; } = [];

    public Subscription? ActiveSubscription => Subscriptions
        .Where(s => s.Active)
        .OrderByDescending(s => s.CreatedAt)
        .FirstOrDefault();
}