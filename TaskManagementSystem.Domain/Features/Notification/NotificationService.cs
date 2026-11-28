using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Database.AppDbContextModels;
using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.Notification;

public class NotificationService(AppDbContext dbContext) : INotificationService
{
    public async Task<Result<NotificationResponseModel>> SaveNotificationAsync(
        CreateNotificationRequestModel request,
        CancellationToken cancellationToken = default)
    {
        var entity = new TblNotification
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            TaskId = request.TaskId,
            Title = request.Title,
            Body = request.Body,
            IsSent = false,
            CreatedAt = DateTime.UtcNow
        };

        await dbContext.Notifications.AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<NotificationResponseModel>.Success(
            new NotificationResponseModel(
                entity.Id,
                entity.UserId,
                entity.TaskId,
                entity.Title,
                entity.Body,
                entity.IsSent,
                entity.CreatedAt),
            "Notification saved to history.");
    }

    public async Task<Result> MarkAsSentAsync(Guid notificationId, CancellationToken cancellationToken = default)
    {
        var entity = await dbContext.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId, cancellationToken);
        if (entity is null)
        {
            return Result.Failure($"Notification '{notificationId}' was not found.");
        }

        entity.IsSent = true;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success("Notification marked as sent.");
    }

    public async Task<Result<List<NotificationResponseModel>>> GetNotificationsAsync(
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Notifications.AsNoTracking();

        if (userId.HasValue)
        {
            query = query.Where(n => n.UserId == userId.Value);
        }

        var notifications = await query
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new NotificationResponseModel(
                n.Id,
                n.UserId,
                n.TaskId,
                n.Title,
                n.Body,
                n.IsSent,
                n.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<List<NotificationResponseModel>>.Success(notifications);
    }
}
