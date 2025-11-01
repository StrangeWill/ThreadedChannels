namespace ThreadedChannels.Data.Extensions;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ThreadedChannels.Data;
using ThreadedChannels.Data.Helpers;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddThreadedChannelsDatabase(this IServiceCollection services, IConfigurationManager configurationManager)
    {
        var connectionString = configurationManager.GetConnectionString("ThreadedChannelsContext");
        connectionString = ConnectionStringParser.ParseConnectionString(connectionString);

        services.AddDbContext<ThreadedChannelsContext>(options =>
        {
            options.UseNpgsql(connectionString);
        });

        return services;
    }
}