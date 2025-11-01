using Microsoft.EntityFrameworkCore;
using SlackNet.WebApi;
using ThreadedChannels.Data;
using ThreadedChannels.Data.Models;

namespace ThreadedChannels.Core.Services;

public class UserService(ThreadedChannelsContext database) : IUserService
{
    public async Task<User> FindOrCreateUser(
        OpenIdUserInfoResponse userInfo,
        CancellationToken cancellationToken = default)
    {
        var userId = userInfo.UserId;
        var user = await database.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        if (user is not null)
        {
            return user;
        }

        user = new User
        {
            UserId = userId,
            TeamId = userInfo.TeamId,
            Email = userInfo.Email
        };

        var organization = await database.Organizations
            .FirstOrDefaultAsync(o => o.SlackTeamId == userInfo.TeamId, cancellationToken)
            ?? throw new Exception("Organization not found");

        organization.Users.Add(user);
        await database.SaveChangesAsync(cancellationToken);

        return user;
    }

    public async Task<User> FindUser(Guid userId, CancellationToken cancellationToken = default)
    {
        return await database.Users
            .Include(u => u.Organization)
                .ThenInclude(o => o.Subscriptions)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new Exception("User not found");
    }
}