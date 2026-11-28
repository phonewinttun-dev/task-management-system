using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.Notification;

public interface INotificationService
{
    Task<Result<NotificationResponseModel>> SaveNotificationAsync(
        CreateNotificationRequestModel request,
        CancellationToken cancellationToken = default);

    Task<Result> MarkAsSentAsync(
        Guid notificationId,
        CancellationToken cancellationToken = default);

    Task<Result<List<NotificationResponseModel>>> GetNotificationsAsync(
        Guid? userId = null,
        CancellationToken cancellationToken = default);
}
