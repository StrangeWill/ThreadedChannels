namespace ThreadedChannels.Core.Models;

public class GotifyMessage
{
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public int Priority { get; set; } = 5;
    public bool Markdown { get; set; }
    public Uri? Url { get; set; }
    public Uri? Image { get; set; }
    public Uri? Intent { get; set; }
}