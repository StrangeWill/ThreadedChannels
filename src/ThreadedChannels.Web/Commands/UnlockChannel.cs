using SlackNet;
using SlackNet.Interaction;
using ThreadedChannels.Data;
using ThreadedChannels.Web.Helpers;

namespace ThreadedChannels.Web.Commands;

public class UnlockChannel(
    OrganizationHelper organizationHelper,
    ThreadedChannelsContext database,
    ISlackApiClient slack) : ISlashCommandHandler
{
    public const string SlashCommand = "/thread-unlock";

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
                        Text = "Only Administrators can unlock channels. " +
                            "Please contact an Administrator for assistance.",
                    },
                    ResponseType = ResponseType.Ephemeral,
                };
            }
        }

        var subscription = org.ActiveSubscription;
        if (subscription is null)
        {
            return new SlashCommandResponse()
            {
                Message = new SlackNet.WebApi.Message
                {
                    Text = "Your organization has does not have an active subscription to ThreadedChannels.",
                },
                ResponseType = ResponseType.Ephemeral,
            };
        }

        var channel = org.Channels.FirstOrDefault(c => c.SlackChannelId == command.ChannelId) ?? new Data.Models.Channel
        {
            Name = command.ChannelName,
            OrganizationId = org.Id,
            SlackChannelId = command.ChannelId,
        };

        var previouslyLocked = channel.ThreadsOnly;
        channel.ThreadsOnly = false;
        if (channel.Id == Guid.Empty)
        {
            database.Channels.Add(channel);
        }
        else
        {
            database.Channels.Update(channel);
        }

        if (previouslyLocked)
        {
            subscription.ChannelCount--;
        }
        await database.SaveChangesAsync();

        return new SlashCommandResponse()
        {
            Message = new SlackNet.WebApi.Message
            {
                Text = "This channel is now unlocked from threaded conversations only.",
            },
            ResponseType = ResponseType.InChannel,
        };
    }
}