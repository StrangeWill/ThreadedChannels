using System.Text.Json;
using SlackNet;
using SlackNet.Blocks;
using SlackNet.Interaction;
using ThreadedChannels.Web.Helpers;
using ThreadedChannels.Web.Models;
using ThreadedChannels.Web.Services;

namespace ThreadedChannels.Web.Handlers;

public class StartThreadHandler(
    ISlackApiClient slack,
    DeleteEphemeral deleteEphemeral,
    OrganizationHelper organizationHelper) : IBlockActionHandler<ButtonAction>
{
    public const string ActionId = "start_thread";
    public const string Trigger = "modal demo";
    public const string OpenModal = "open_modal";
    public const string TitleActionId = "title_input";
    public const string BodyActionId = "body_input";

    public async Task Handle(ButtonAction action, BlockActionRequest request)
    {
        var buttonActionModel = JsonSerializer.Deserialize<StartThreadModel>(action.Value);
        var org = await organizationHelper.GetOrganization(request.Team.Id);

        if (buttonActionModel is null || org is null)
        {
            return;
        }

        await deleteEphemeral.Delete(request.ResponseUrl);

        await slack.WithAccessToken(org.BotToken).Views.Open(request.TriggerId, new ModalViewDefinition
        {
            Title = "Create Thread",
            CallbackId = StartThreadModalHandler.ModalCallbackId,
            Blocks =
                    {
                        new InputBlock
                            {
                                Label = "Thread Title",
                                BlockId = "input_block",
                                Optional = false,
                                Element = new PlainTextInput
                                    {
                                        ActionId = TitleActionId,
                                        InitialValue = buttonActionModel.OriginalMessage,
                                    }
                            },
                        new InputBlock
                            {
                                Label = "Body",
                                BlockId = "rich_text_block",
                                Optional = false,
                                Element = new RichTextInput
                                    {
                                        ActionId = BodyActionId,
                                        Placeholder = "Enter some text to show as the first reply to the thread"
                                    }
                            },
                    },
            Submit = "Submit",
            NotifyOnClose = true,
            PrivateMetadata = JsonSerializer.Serialize(new ModalMetadata(request.Channel.Id, request.Channel.Name))
        });
    }
}