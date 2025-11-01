using Microsoft.EntityFrameworkCore;
using SlackNet;
using ThreadedChannels.Core.Config;
using ThreadedChannels.Core.Services;
using ThreadedChannels.Data;
using ThreadedChannels.Data.Models;

namespace ThreadedChannels.Web.Services;

public class InstallService(
    ILogger<InstallService> logger,
    ISlackApiClient slackClient,
    SlackConfig slackConfig,
    ThreadedChannelsContext threadedChannelsContext,
    GotifyService gotifyService)
{
    public async Task<bool> Install(string code)
    {
        try
        {
            var oauthResponse = await slackClient.OAuthV2.Access(
                slackConfig.ClientId,
                slackConfig.ClientSecret,
                code,
                grantType: "authorization_code",
                redirectUrl: "",
                refreshToken: "",
                CancellationToken.None);

            var existingOrganization = await threadedChannelsContext.Organizations
                .FirstOrDefaultAsync(o => o.SlackTeamId == oauthResponse.Team!.Id);

            if (existingOrganization is not null)
            {
                // Reinstall, just update
                existingOrganization.BotToken = oauthResponse.AccessToken!;
                existingOrganization.BotScope = oauthResponse.Scope!;
                existingOrganization.AppId = oauthResponse.AppId!;
                existingOrganization.UserId = oauthResponse.AuthedUser!.Id!;
                existingOrganization.UserToken = oauthResponse.AuthedUser!.AccessToken!;
                existingOrganization.UserScope = oauthResponse.AuthedUser!.Scope!;
                await threadedChannelsContext.SaveChangesAsync();
                return true;
            }

            // Create the organization with a Free Subscription
            var organization = threadedChannelsContext.Organizations.Add(
                new Organization()
                {
                    Name = oauthResponse.Team!.Name!,
                    BotToken = oauthResponse.AccessToken!,
                    BotUserId = oauthResponse.BotUserId!,
                    BotScope = oauthResponse.Scope!,
                    AppId = oauthResponse.AppId!,
                    UserId = oauthResponse.AuthedUser!.Id!,
                    UserToken = oauthResponse.AuthedUser!.AccessToken!,
                    UserScope = oauthResponse.AuthedUser!.Scope!,
                    SlackTeamId = oauthResponse.Team!.Id!,
                    Active = true,
                    Subscriptions = [new Subscription()
                    {
                        Active = true,
                        Level = SubscriptionLevel.Free
                    }]
                }
            );

            await threadedChannelsContext.SaveChangesAsync();
            await gotifyService.Send("ThreadedChannels Install", $"Organization {organization.Entity.Name} has installed!");
            return true;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error installing organization");
            return false;
        }
    }
}