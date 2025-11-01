using SlackNet.Blocks;
using SlackNet.Interaction;
using ThreadedChannels.Web.Services;

namespace ThreadedChannels.Web.Handlers;

public class CancelThreadHandler(DeleteEphemeral deleteEphemeral) : IBlockActionHandler<ButtonAction>
{
    public const string ActionId = "cancel_thread";

    public async Task Handle(ButtonAction action, BlockActionRequest request)
    {
        await deleteEphemeral.Delete(request.ResponseUrl);
    }
}