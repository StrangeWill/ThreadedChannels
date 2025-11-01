using System.Text.Json;
using SlackNet;
using SlackNet.Blocks;
using SlackNet.Events;
using ThreadedChannels.Core.Services;
using ThreadedChannels.Web.Commands;
using ThreadedChannels.Web.Helpers;
using ThreadedChannels.Web.Models;

namespace ThreadedChannels.Web.Handlers;

public class MessageEventHandler(
    ILogger<MessageEventHandler> logger,
    OrganizationHelper organizationHelper,
    ISlackApiClient slack,
    ISubscriptionService subscriptionService) : IEventHandler<MessageEvent>
{
    private readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public async Task Handle(MessageEvent messageEvent)
    {
        // Skip messages that we don't care about
        if (messageEvent.BotId is not null || messageEvent.User is null || messageEvent.Subtype == "message_deleted" || messageEvent.Subtype == "message_changed" || messageEvent.Subtype == "channel_join")
        {
            return;
        }

        // Handle file uploads a bit differently -- we only want to warn the user, and don't get the Team in the event
        // but if it's in a thread, ignore it completely
        if (messageEvent.Subtype == "file_share" && messageEvent.ThreadTs is not null)
        {
            return;
        }

        if (messageEvent.Subtype == "file_share")
        {
            var channelOrg = await organizationHelper.GetOrganizationByChannel(messageEvent.Channel);
            if (channelOrg is null || subscriptionService.ExceededThreadLimit(channelOrg.ActiveSubscription))
            {
                return;
            }

            await slack.WithAccessToken(channelOrg.BotToken).Chat.PostEphemeral(messageEvent.User, new SlackNet.WebApi.Message
            {
                Channel = messageEvent.Channel,
                Text = "Please don't upload files directly to this channel. " +
                "This channel is for threaded conversations only. " +
                "Please start a thread, and upload the file there.",
            });

            return;
        }

        var org = await organizationHelper.GetOrganization(messageEvent.Team);
        if (org is null)
        {
            return;
        }

        var subscription = org.ActiveSubscription;

        if (subscription is null || subscriptionService.ExceededThreadLimit(subscription))
        {
            return;
        }

        if (messageEvent.Text.StartsWith(LockChannel.SlashCommand) || messageEvent.Text.StartsWith(UnlockChannel.SlashCommand))
        {
            return;
        }

        var channel = org.Channels.FirstOrDefault(c => c.SlackChannelId == messageEvent.Channel);
        if (channel is null)
        {
            logger.LogWarning("Channel not found for team {TeamId} and channel {ChannelId}", messageEvent.Team, messageEvent.Channel);
            return;
        }

        if (channel.ThreadsOnly
             && messageEvent.ThreadTs is null
             && messageEvent.BotId is null)
        {
            var buttonAction = new StartThreadModel()
            {
                ChannelId = messageEvent.Channel,
                OriginalMessage = messageEvent.Text,
            };
            var buttonActionJson = JsonSerializer.Serialize(buttonAction, JsonOptions);

            await slack.WithAccessToken(org.UserToken).Chat.Delete(messageEvent.Ts, messageEvent.Channel, asUser: true);
            await slack.WithAccessToken(org.BotToken).Chat.PostEphemeral(messageEvent.User, new SlackNet.WebApi.Message
            {
                Channel = messageEvent.Channel,
                Username = "Threaded Channels",
                Blocks =
                {
                    new SectionBlock
                    {
                        Text = "This channel is for threaded conversations only. Would you like to start a new thread?",
                    },
                    new ActionsBlock
                    {
                        Elements =
                        {
                            new Button
                            {
                                ActionId = StartThreadHandler.ActionId,
                                Style = ButtonStyle.Primary,
                                Text = "Start Thread",
                                Value = buttonActionJson,
                            },
                            new Button
                            {
                                ActionId = CancelThreadHandler.ActionId,
                                Style = ButtonStyle.Danger,
                                Text = "Cancel",
                            },
                        },
                    }
                }
            });
        }
    }
}