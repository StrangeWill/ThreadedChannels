namespace ThreadedChannels.Core.Config;

public class GotifyConfig
{
    public const string Section = "Gotify";
    public const string HttpClientName = "Gotify";
    public Uri ServerUrl { get; set; } = null!;
    public string AppToken { get; set; } = null!;
}