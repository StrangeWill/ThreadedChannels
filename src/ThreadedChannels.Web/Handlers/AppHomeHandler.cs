using SlackNet;
using SlackNet.Blocks;
using SlackNet.Events;
using ThreadedChannels.Core.Services;
using ThreadedChannels.Data.Models;
using ThreadedChannels.Web.Helpers;

namespace ThreadedChannels.Web.Handlers;

public class AppHomeHandler(
    ISlackApiClient slack,
    OrganizationHelper organizationHelper,
    ILogger<AppHomeHandler> logger,
    ISubscriptionService subscriptionService,
    IHttpContextAccessor httpContextAccessor) : BaseHandler(httpContextAccessor), IEventHandler<AppHomeOpened>
{
    private readonly SectionBlock ManualInstructions = new()
    {

        Text = new Markdown("1. To lock a channel to only threads, join it and run: `/thread-lock`.\n" +
                            "2. To unlock a channel to only threads, join it and run `/thread-unlock`.\n\n" +
                            "That's it! The bot will then join the channel and enforce the rules.")
    };

    public async Task Handle(AppHomeOpened slackEvent)
    {
        if (slackEvent.Tab is not AppHomeTab.Home)
        {
            return;
        }
        var org = await GetOrganization(slackEvent);

        if (org is null)
        {
            return;
        }

        var isAdmin = false;
        try
        {
            var user = await slack.WithAccessToken(org.BotToken).Users.Info(slackEvent.User);
            isAdmin = user.IsAdmin;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error getting user info");
        }

        var homeView = new HomeViewDefinition
        {
            Blocks =
            {
                new HeaderBlock
                {
                    Text = "Welcome to ThreadedChannels!"
                },
                new SectionBlock
                {
                    Text = new Markdown("ThreadedChannels is a Slack app that helps you keep your channels clean by keeping conversations to threads.")
                },
                new SectionBlock
                {
                    Text = new Markdown("_Note that ThreadedChannels needs to be installed by an administrator to work properly._"),
                },
            }
        };

        // Admins get controls for managing channels and the subscription
        if (isAdmin)
        {
            var subscription = org.ActiveSubscription;
            var manageUrl = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development"
                ? "https://threaded-channels.ngrok.io/manage"
                : "https://threadedchannels.com/manage";

            homeView.Blocks.Add(new DividerBlock());
            homeView.Blocks.Add(new HeaderBlock
            {
                Text = "Getting Started"
            });
            homeView.Blocks.Add(new SectionBlock
            {
                Text = new Markdown("You can lock and unlock channels to only allow threads by "
                                    + "using these commands:")
            });
            homeView.Blocks.Add(ManualInstructions);
            homeView.Blocks.Add(new DividerBlock());

            if (subscription is not null)
            {
                var subscriptionLimits = subscription.GetSubscriptionLimitStrings();
                var exceededThreads = subscriptionService.ExceededThreadLimit(subscription);
                var exceededChannels = subscriptionService.ExceededChannelLimit(subscription);
                var endDateString = subscription.EndDate.ToString("D");
                var threadCount = subscription.ThreadCount;
                var channelCount = subscription.ChannelCount;

                homeView.Blocks.Add(new HeaderBlock
                {
                    Text = "Subscription"
                });
                homeView.Blocks.Add(new SectionBlock
                {
                    Text = new Markdown($"Your current subscription level is \"*{subscription.Level}*\".")
                });
                homeView.Blocks.Add(new SectionBlock
                {
                    Text = new Markdown("Your organization has used:\n" +
                    $"- {threadCount} of {subscriptionLimits.Threads} threads" +
                    $"{(exceededThreads ? " (limit reached)" : "")}\n" +
                    $"- {channelCount} of {subscriptionLimits.Channels} channels" +
                    $"{(exceededChannels ? " (limit reached)" : "")}"),
                });
                homeView.Blocks.Add(new SectionBlock
                {
                    Text = new Markdown($"This monthly billing cycle ends on {endDateString}.")
                });
                homeView.Blocks.Add(new SectionBlock
                {
                    Text = "Manage your Subscription on our website:",
                    Accessory = new Button
                    {
                        Text = "Manage Subscription",
                        Style = ButtonStyle.Primary,
                        Url = manageUrl
                    }
                });
                homeView.Blocks.Add(new DividerBlock());
            }

            homeView.Blocks.Add(new HeaderBlock
            {
                Text = "Configuration"
            });
            var lockUnlockOption = new SlackNet.Blocks.Option
            {
                Text = "Allow Users to Lock/Unlock Channels?",
                Value = "lock_unlock"
            };
            homeView.Blocks.Add(new ActionsBlock
            {
                Elements =
                {
                    new CheckboxGroup
                    {
                        ActionId = "configuration",
                        Options = [lockUnlockOption],
                        InitialOptions = org.AllowUsersToLockChannels ? [lockUnlockOption] : []
                    }
                }
            });
        }

        await slack.WithAccessToken(org.BotToken).Views.Publish(slackEvent.User, homeView, slackEvent.View?.Hash);

        // new HeaderBlock
        // {
        //     Text = "Channels"
        // },
        // new ActionsBlock
        // {
        //     Elements =
        //     {
        //         new CheckboxGroup
        //         {
        //             ActionId = "channel_filter",
        //             Options = org.Channels.Select(c => new SlackNet.Blocks.Option { Text = c.Name, Value = c.Id.ToString() }).ToList()
        //         }
        //     }
        // },
        // new InputBlock
        // {
        //     Label = "Select a channel",
        //     Element = new ChannelSelectMenu
        //     {
        //         ActionId = "channel_select",
        //         Placeholder = "Select a channel",
        //     }
        // },
    }

    private async Task<Organization?> GetOrganization(AppHomeOpened slackEvent)
    {
        if (TeamId is null && slackEvent.View is null)
        {
            return null;
        }

        if (TeamId is null)
        {
            return await organizationHelper.GetOrganization(slackEvent.View.AppInstalledTeamId);
        }

        return await organizationHelper.GetOrganization(TeamId);
    }
}