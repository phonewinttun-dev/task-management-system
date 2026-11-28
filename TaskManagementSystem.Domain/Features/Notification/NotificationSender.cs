using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Microsoft.Extensions.Logging;
using TaskManagementSystem.Shared;
using FcmNotification = FirebaseAdmin.Messaging.Notification;

namespace TaskManagementSystem.Domain.Features.Notification;

public class NotificationSender(ILogger<NotificationSender> logger) : INotificationSender
{
    public async Task<Result<string>> SendAsync(
        SendPushNotificationModel model,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(model.DeviceToken))
        {
            logger.LogWarning(
                "Skipping Firebase push for notification {NotificationId}: user has no DeviceToken.",
                model.NotificationId);
            return Result<string>.Failure("Device token is missing.");
        }

        if (FirebaseApp.DefaultInstance is null)
        {
            logger.LogError("FirebaseApp is not initialized. Check Firebase:ServiceAccountPath in appsettings.json.");
            return Result<string>.Failure("FirebaseApp is not initialized.");
        }

        var message = new Message
        {
            Token = model.DeviceToken,
            Notification = new FcmNotification
            {
                Title = model.Title,
                Body = model.Body
            },
            Data = model.Data
        };

        try
        {
            var response = await FirebaseMessaging.DefaultInstance.SendAsync(message, cancellationToken);
            logger.LogInformation(
                "Firebase push sent successfully for notification {NotificationId}. MessageId: {MessageId}",
                model.NotificationId,
                response);
            return Result<string>.Success(response, "Push notification sent successfully.");
        }
        catch (FirebaseMessagingException ex)
        {
            logger.LogWarning(
                ex,
                "Firebase push failed for notification {NotificationId} (MessagingErrorCode: {ErrorCode}).",
                model.NotificationId,
                ex.MessagingErrorCode);
            return Result<string>.Failure($"Firebase messaging error: {ex.Message}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error sending Firebase push for notification {NotificationId}.", model.NotificationId);
            return Result<string>.Failure($"Failed to send push notification: {ex.Message}");
        }
    }
}
