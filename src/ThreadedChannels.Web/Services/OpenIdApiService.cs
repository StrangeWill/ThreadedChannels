using System.Collections;
using SlackNet;
using SlackNet.WebApi;

namespace ThreadedChannels.Web.Services;

public class OpenIdApiService(ISlackApiClient slackApiClient)
{
    public async Task<OpenIdTokenResponse> Token(
        string clientId,
        string clientSecret,
        string code,
        string grantType,
        string redirectUrl,
        string? refreshToken,
        CancellationToken cancellationToken = default)
    {
        return await slackApiClient.Post<OpenIdTokenResponse>(
            "openid.connect.token",
            [],
            new MySlackFormContent
            {
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "code", code },
                { "grant_type", grantType },
                { "redirect_uri", redirectUrl },
                { "refresh_token", refreshToken ?? "" }
            },
            cancellationToken);
    }

    public async Task<OpenIdUserInfoResponse> UserInfo(string accessToken, CancellationToken cancellationToken = default)
    {
        return await slackApiClient.WithAccessToken(accessToken).Post<OpenIdUserInfoResponse>("openid.connect.userInfo", [], cancellationToken);
    }
}

public class MySlackFormContent : IEnumerable
{
    private readonly List<KeyValuePair<string, string>> _fields = new();

    public void Add(string key, string value) => _fields.Add(new KeyValuePair<string, string>(key, value));

    public IEnumerator GetEnumerator() => _fields.GetEnumerator();

    public static implicit operator FormUrlEncodedContent(MySlackFormContent content) => new(content._fields.Where(f => f.Value != null));
}