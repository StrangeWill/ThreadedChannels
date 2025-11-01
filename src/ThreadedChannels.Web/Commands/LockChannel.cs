using SlackNet;
using SlackNet.Interaction;
using ThreadedChannels.Core.Services;
using ThreadedChannels.Data;
using ThreadedChannels.Web.Helpers;

namespace ThreadedChannels.Web.Commands;

public class LockChannel(
    OrganizationHelper organizationHelper,
    ThreadedChannelsContext database,
    ISubscriptionService subscriptionService,
    ISlackApiClient slack) : ISlashCommandHandler
{
    public const string SlashCommand = "/thread-lock";

    public async Task<SlashCommandResponse> Handle(SlashCommand command)
    {
        var org = await organizationHelper.GetOrganization(command.TeamId);
        if (org is null)
        {
            return organizationHelper.InactiveOrganizationResponse();
        }

        if (org.AllowUsersToLockChannels is false)
        {
            var user = await slack.WithAccessToken(org.BotToken).Users.Info(command.UserId);
            if (user.IsAdmin is false)
            {
                return new SlashCommandResponse()
                {
                    Message = new SlackNet.WebApi.Message
                    {
                        Text = "Only Administrators can lock channels. " +
                            "Please contact an Administrator for assistance.",
                    },
                    ResponseType = ResponseType.Ephemeral,
                };
            }
        }

        var subscription = org.ActiveSubscription;
        if (subscription is null || subscriptionService.ExceededChannelLimit(subscription))
        {
            return new SlashCommandResponse()
            {
                Message = new SlackNet.WebApi.Message
                {
                    Text = "Your organization has exceeded the number of channels allowed by your subscription.",
                },
                ResponseType = ResponseType.Ephemeral,
            };
        }

        var channel = org.Channels.FirstOrDefault(c => c.SlackChannelId == command.ChannelId) ?? new Data.Models.Channel
        {
            OrganizationId = org.Id,
            SlackChannelId = command.ChannelId,
            Name = command.ChannelName,
        };

        channel.ThreadsOnly = true;
        if (channel.Id == Guid.Empty)
        {
            database.Channels.Add(channel);
        }
        else
        {
            database.Channels.Update(channel);
        }

        subscription.ChannelCount++;
        await database.SaveChangesAsync();

        // Make sure that the bot is in this channel to receive webhooks
        await slack.WithAccessToken(org.BotToken).Conversations.Join(command.ChannelId);

        return new SlashCommandResponse()
        {
            Message = new SlackNet.WebApi.Message
            {
                Text = "This channel is now locked for threaded conversations only.",
            },
            ResponseType = ResponseType.InChannel,
        };
    }
}