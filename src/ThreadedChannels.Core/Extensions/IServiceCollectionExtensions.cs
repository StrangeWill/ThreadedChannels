using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ThreadedChannels.Core.Services;

namespace ThreadedChannels.Core.Extensions;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddTransient<IUserService, UserService>();

        return services;
    }
}