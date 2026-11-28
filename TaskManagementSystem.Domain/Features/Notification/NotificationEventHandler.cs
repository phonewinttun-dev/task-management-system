using MediatR;

namespace TaskManagementSystem.Domain.Features.Notification;

public class NotificationEventHandler(
    INotificationSender notificationSender,
    INotificationService notificationService) : INotificationHandler<TaskAssignedNotificationEvent>
{
    public async System.Threading.Tasks.Task Handle(TaskAssignedNotificationEvent notification, CancellationToken cancellationToken)
    {
        var sendResult = await notificationSender.SendAsync(
            new SendPushNotificationModel(
                notification.NotificationId,
                notification.DeviceToken,
                notification.Title,
                notification.Body,
                new Dictionary<string, string>
                {
                    ["notificationId"] = notification.NotificationId.ToString(),
                    ["taskId"] = notification.TaskId.ToString(),
                    ["assignedTo"] = notification.AssignedToUserId.ToString()
                }),
            cancellationToken);

        if (sendResult.IsSuccess)
        {
            await notificationService.MarkAsSentAsync(notification.NotificationId, cancellationToken);
        }
    }
}
