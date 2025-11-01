using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThreadedChannels.Data.Models;

public class Thread
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }
    [ForeignKey("Organization")]
    public Guid OrganizationId { get; set; }
    public virtual Organization Organization { get; set; } = null!;
    [ForeignKey("Channel")]
    public Guid ChannelId { get; set; }
    public string ThreadTs { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Username { get; set; } = null!;
    public virtual Channel Channel { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}