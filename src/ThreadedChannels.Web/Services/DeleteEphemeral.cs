namespace ThreadedChannels.Web.Services;

public class DeleteEphemeral(IHttpClientFactory httpClientFactory)
{
    public async Task Delete(string responseUrl)
    {
        var client = httpClientFactory.CreateClient();
        var response = await client.PostAsJsonAsync(responseUrl, new { delete_original = true });
        response.EnsureSuccessStatusCode();
    }
}