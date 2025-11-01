using System.Text.Json.Serialization;

namespace ThreadedChannels.Web.Models;

public class StartThreadModel
{
    [JsonPropertyName("channel_id")]
    public required string ChannelId { get; set; }

    [JsonPropertyName("original_message")]
    public required string OriginalMessage { get; set; }
}


public record ModalMetadata(string ChannelId, string ChannelName);