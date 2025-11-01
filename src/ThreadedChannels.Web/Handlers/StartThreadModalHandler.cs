using System.Text.Json;
using SlackNet;
using SlackNet.Blocks;
using SlackNet.Interaction;
using ThreadedChannels.Core.Services;
using ThreadedChannels.Data;
using ThreadedChannels.Web.Helpers;
using ThreadedChannels.Web.Models;

namespace ThreadedChannels.Web.Handlers;

public class StartThreadModalHandler(
    ISlackApiClient slack,
    OrganizationHelper organizationHelper,
    ISubscriptionService subscriptionService,
    ThreadedChannelsContext database) : IViewSubmissionHandler
{
    public const string ModalCallbackId = "start_thread_modal";

    public async Task<ViewSubmissionResponse> Handle(ViewSubmission viewSubmission)
    {
        var org = await organizationHelper.GetOrganization(viewSubmission.Team.Id);

        if (org is null)
        {
            return ViewSubmissionResponse.Null;
        }

        var subscription = org.ActiveSubscription;

        if (subscription is null || subscriptionService.ExceededThreadLimit(subscription))
        {
            return ViewSubmissionResponse.Null;
        }

        var metadata = JsonSerializer.Deserialize<ModalMetadata>(viewSubmission.View.PrivateMetadata)
            ?? throw new InvalidOperationException("Metadata not found");

        var title = viewSubmission.View.State.GetValue<PlainTextInputValue>(StartThreadHandler.TitleActionId).Value;
        var body = viewSubmission.View.State.GetValue<RichTextInputValue>(StartThreadHandler.BodyActionId).RichTextValue;

        var user = await slack.WithAccessToken(org.BotToken).Users.Info(viewSubmission.User.Id);
        var name = string.IsNullOrEmpty(user.Profile.DisplayName) ? user.Name : user.Profile.DisplayName;

        var threadMessage = await slack.WithAccessToken(org.BotToken).Chat.PostMessage(new SlackNet.WebApi.Message
        {
            Channel = metadata.ChannelId,
            Text = title,
            Username = name,
            IconUrl = user.Profile.Image192,
        });

        await slack.WithAccessToken(org.BotToken).Chat.PostMessage(new SlackNet.WebApi.Message
        {
            Channel = metadata.ChannelId,
            ThreadTs = threadMessage.Ts,
            Username = name,
            IconUrl = user.Profile.Image192,
            Blocks =
            {
                body
            }
        });

        var channel = org.Channels.FirstOrDefault(c => c.SlackChannelId == metadata.ChannelId);
        if (channel is not null)
        {
            await database.Threads.AddAsync(new Data.Models.Thread
            {
                OrganizationId = org.Id,
                ChannelId = channel.Id,
                ThreadTs = threadMessage.Ts,
                Title = title,
                Username = user.Profile.DisplayName,
            });
        }

        subscription.ThreadCount++;
        await database.SaveChangesAsync();

        return ViewSubmissionResponse.Null;
    }

    public Task HandleClose(ViewClosed viewClosed)
    {
        return Task.CompletedTask;
    }
}
