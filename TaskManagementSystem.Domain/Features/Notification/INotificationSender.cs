using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.Notification;

public interface INotificationSender
{
    Task<Result<string>> SendAsync(SendPushNotificationModel model, CancellationToken cancellationToken = default);
}
