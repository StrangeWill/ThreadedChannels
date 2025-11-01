namespace ThreadedChannels.Core.Config;

public class SentryConfig
{
    public const string Section = "Sentry";
    public string Dsn { get; set; } = "";
    public bool Debug { get; set; } = false;
    public double TracesSampleRate { get; set; } = 1.0;
}