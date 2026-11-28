using MediatR;

namespace TaskManagementSystem.Domain.Features.Notification;

public record TaskAssignedNotificationEvent(
    Guid NotificationId,
    Guid TaskId,
    Guid AssignedToUserId,
    string? DeviceToken,
    string Title,
    string Body) : INotification;
