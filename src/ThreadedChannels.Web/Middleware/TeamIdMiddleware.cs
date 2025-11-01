using System.Text.Json;

namespace ThreadedChannels.Web.Middleware;

public class TeamIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // Read the team_id from the request body
        if (context.Request.HasJsonContentType() && context.Request.Body is not null)
        {
            context.Request.EnableBuffering();
            var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
            var json = JsonDocument.Parse(body);

            // Rewind the stream so it can be read again
            context.Request.Body.Position = 0;

            if (json.RootElement.TryGetProperty("team_id", out var teamId))
            {
                context.Items["TeamId"] = teamId.GetString();
            }
        }

        await next(context);
    }
}