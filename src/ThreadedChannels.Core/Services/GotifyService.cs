using System.Net.Mime;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using ThreadedChannels.Core.Config;
using ThreadedChannels.Core.Models;

namespace ThreadedChannels.Core.Services;

public class GotifyService(
    GotifyConfig config,
    IHttpClientFactory httpClientFactory,
    ILogger<GotifyService> logger)
{
    private readonly HttpClient HttpClient = httpClientFactory.CreateClient(GotifyConfig.HttpClientName);
    private readonly ILogger<GotifyService> Logger = logger;
    private readonly JsonSerializerOptions JsonSerializerSettings = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Send a message to the Gotify server.
    /// </summary>
    /// <param name="message"></param>
    public async Task<bool> Send(GotifyMessage message)
    {
        try
        {
            using var json = new StringContent(
                   JsonSerializer.Serialize(message, JsonSerializerSettings),
                   Encoding.UTF8,
                   MediaTypeNames.Application.Json);

            var httpResponse = await HttpClient.PostAsync($"message?token={config.AppToken}", json);
            httpResponse.EnsureSuccessStatusCode();
        }
        catch (HttpRequestException e)
        {
            Logger.LogError(e, "Failed to send message to Gotify server.");
            return false;
        }

        return true;
    }

    /// <summary>
    /// Send a message to the Gotify server.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="message"></param>
    /// <param name="priority"></param>
    /// <returns></returns>
    public async Task<bool> Send(string title, string message, int priority = 5)
    {
        return await Send(new GotifyMessage
        {
            Title = title,
            Message = message,
            Priority = priority
        });
    }
}