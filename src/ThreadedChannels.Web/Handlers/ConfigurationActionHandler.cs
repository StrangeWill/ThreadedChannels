using SlackNet.Blocks;
using SlackNet.Interaction;
using ThreadedChannels.Data;
using ThreadedChannels.Web.Helpers;

namespace ThreadedChannels.Web.Handlers;

public class ConfigurationActionHandler(
    OrganizationHelper organizationHelper,
    ThreadedChannelsContext database) : IBlockActionHandler<CheckboxGroupAction>
{
    public const string ActionId = "configuration";

    public async Task Handle(CheckboxGroupAction action, BlockActionRequest request)
    {
        var org = await organizationHelper.GetOrganization(request.Team.Id);
        if (org is null)
        {
            return;
        }

        if (action.SelectedOptions.Any(o => o.Value == "lock_unlock"))
        {
            org.AllowUsersToLockChannels = true;
        }
        else
        {
            org.AllowUsersToLockChannels = false;
        }

        await database.SaveChangesAsync();
    }
}