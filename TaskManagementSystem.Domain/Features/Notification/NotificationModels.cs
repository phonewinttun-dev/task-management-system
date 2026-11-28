namespace TaskManagementSystem.Domain.Features.Notification;

public record NotificationResponseModel(
    Guid Id,
    Guid UserId,
    Guid TaskId,
    string Title,
    string Body,
    bool IsSent,
    DateTime CreatedAt);

public record CreateNotificationRequestModel(
    Guid UserId,
    Guid TaskId,
    string Title,
    string Body);

public record SendPushNotificationModel(
    Guid NotificationId,
    string? DeviceToken,
    string Title,
    string Body,
    Dictionary<string, string>? Data = null);
