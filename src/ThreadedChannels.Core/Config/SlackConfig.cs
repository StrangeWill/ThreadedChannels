namespace ThreadedChannels.Core.Config;

public class SlackConfig
{
    public const string Section = "SlackConfig";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    public string SigningSecret { get; set; } = "";
    public string VerificationToken { get; set; } = "";
    public string UserOauthToken { get; set; } = "";
    public string BotUserOauthToken { get; set; } = "";
    public string AuthRedirectUri { get; set; } = "";
}