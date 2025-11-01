using Microsoft.EntityFrameworkCore;
using SlackNet.Interaction;
using ThreadedChannels.Data;
using ThreadedChannels.Data.Models;

namespace ThreadedChannels.Web.Helpers;

public class OrganizationHelper(ThreadedChannelsContext database, ILogger<OrganizationHelper> logger)
{
    public async Task<Organization?> GetOrganizationByBotId(string botId)
    {
        var org = await database.Organizations
            .Include(o => o.Channels)
            .Include(o => o.Subscriptions)
            .FirstOrDefaultAsync(o => o.BotUserId == botId);

        if (org is null)
        {
            logger.LogWarning("Organization not found for BotId {botId}", botId);
            return null;
        }

        if (org.Active is false)
        {
            logger.LogWarning("Organization is not active for BotId {botId}", botId);
            return null;
        }

        return org;
    }

    public async Task<Organization?> GetOrganization(string? teamId)
    {
        if (teamId is null)
        {
            logger.LogWarning("teamId is null");
            return null;
        }

        var org = await database.Organizations
            .Include(o => o.Channels)
            .Include(o => o.Subscriptions)
            .FirstOrDefaultAsync(o => o.SlackTeamId == teamId);

        if (org is null)
        {
            logger.LogWarning("Organization not found for team {TeamId}", teamId);
            return null;
        }

        if (org.Active is false)
        {
            logger.LogWarning("Organization is not active for team {TeamId}", teamId);
            return null;
        }

        return org;
    }

    public async Task<Organization?> GetOrganizationByChannel(string channelId)
    {
        var org = await database.Organizations
            .Include(o => o.Channels)
            .Include(o => o.Subscriptions)
            .FirstOrDefaultAsync(o => o.Channels.Any(c => c.SlackChannelId == channelId));

        if (org is null)
        {
            logger.LogWarning("Organization not found for channel {ChannelId}", channelId);
            return null;
        }

        if (org.Active is false)
        {
            logger.LogWarning("Organization is not active for channel {ChannelId}", channelId);
            return null;
        }

        return org;
    }

    public SlashCommandResponse InactiveOrganizationResponse()
    {
        return new SlashCommandResponse()
        {
            Message = new SlackNet.WebApi.Message
            {
                Text = "Your organization is not active with ThreadedChannels. Contact an administrator.",
            },
            ResponseType = ResponseType.Ephemeral,
        };
    }
}
