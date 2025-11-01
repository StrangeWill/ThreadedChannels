namespace ThreadedChannels.Web.Handlers;

public class BaseHandler(IHttpContextAccessor httpContextAccessor)
{
    private string? teamId = null;
    public string? TeamId
    {
        get
        {
            if (teamId is null)
            {
                var context = httpContextAccessor.HttpContext;
                if (context is not null && context.Items.TryGetValue("TeamId", out var teamIdObject))
                {
                    teamId = teamIdObject?.ToString();
                }
            }
            return teamId;
        }
    }
}