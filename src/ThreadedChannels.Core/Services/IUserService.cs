using SlackNet.WebApi;
using ThreadedChannels.Data.Models;

namespace ThreadedChannels.Core.Services;

public interface IUserService
{
    public Task<User> FindOrCreateUser(
        OpenIdUserInfoResponse userInfo,
        CancellationToken cancellationToken = default);

    public Task<User> FindUser(Guid userId, CancellationToken cancellationToken = default);
}