using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SlackNet;
using ThreadedChannels.Core.Config;
using ThreadedChannels.Core.Services;
using ThreadedChannels.Web.Services;
namespace ThreadedChannels.Web.Controllers;

[Route("auth")]
public class AuthController : Controller
{
    private readonly string SignInUrl;
    private ISlackApiClient Slack { get; }
    private SlackConfig SlackConfig { get; }
    private ILogger<AuthController> Logger { get; }
    private OpenIdApiService OpenIdService { get; }
    private IUserService UserService { get; }

    public AuthController(
        ILogger<AuthController> logger,
        ISlackApiClient slack,
        IOptions<SlackConfig> slackConfig,
        OpenIdApiService openIdApiHelper,
        IUserService userService)
    {
        Logger = logger;
        Slack = slack;
        SlackConfig = slackConfig.Value;
        OpenIdService = openIdApiHelper;
        UserService = userService;

        SignInUrl = "https://slack.com/openid/connect/authorize?scope=openid%20email&response_type=code" +
            $"&client_id={SlackConfig.ClientId}" +
            $"&redirect_uri={SlackConfig.AuthRedirectUri}";
    }

    [HttpGet("")]
    public async Task<IActionResult> Login([FromQuery] string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            // Redirect to the login page if the session is missing
            if (HttpContext.Session.GetString("UserSession") != null)
            {
                return RedirectToAction("Index", "Manage");
            }

            ViewData["SignInUrl"] = SignInUrl;
            return View();
        }

        try
        {
            var token = await OpenIdService.Token(
                SlackConfig.ClientId,
                SlackConfig.ClientSecret,
                code,
                grantType: "authorization_code",
                redirectUrl: SlackConfig.AuthRedirectUri,
                refreshToken: null,
                cancellationToken: default);

            // Attempt to lookup user in slack by token
            var userInfo = await OpenIdService.UserInfo(token.AccessToken);
            if (userInfo == null)
            {
                Logger.LogError("Failed to retrieve user info from Slack");
                return View();
            }

            // Lookup the resulting user in the database, or create one if it doesn't exist
            var user = await UserService.FindOrCreateUser(userInfo);
            if (user == null)
            {
                Logger.LogError("Failed to find or create user");
                return View();
            }

            // Create a session for the user
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            return RedirectToAction("Index", "Manage");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error getting token");
            return View();
        }
    }
}