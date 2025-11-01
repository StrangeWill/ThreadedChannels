using ThreadedChannels.Data.Models;

namespace ThreadedChannels.Core.Services;

public interface ISubscriptionService
{
    bool ExceededThreadLimit(Subscription? subscription);
    bool ExceededChannelLimit(Subscription? subscription);
    Task HandleCheckout(string sessionId, Guid userId);
    Task CancelSubscription(Guid subscriptionId);
    Task CancelAllSubscriptions(Guid organizationId, Guid userId);
    Task UpdateFreeQuotas();
}