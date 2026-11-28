using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Database.AppDbContextModels;
using TaskManagementSystem.Domain.Features.Notification;
using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.Task;

public class TaskService(
    AppDbContext dbContext,
    TaskValidationPolicy validationPolicy,
    INotificationService notificationService,
    IPublisher publisher) : ITaskService
{
    public async System.Threading.Tasks.Task<Result<List<TaskResponseModel>>> GetTasksAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .ToDictionaryAsync(u => u.Id, u => u.Name, cancellationToken);

        var tasks = await dbContext.Tasks
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        var result = tasks.Select(t => new TaskResponseModel(
            t.Id,
            t.Title,
            t.Description,
            t.CreatedBy,
            users.GetValueOrDefault(t.CreatedBy, "Unknown"),
            t.AssignedTo,
            users.GetValueOrDefault(t.AssignedTo, "Unknown"),
            t.Status,
            t.CreatedAt)).ToList();

        return Result<List<TaskResponseModel>>.Success(result);
    }

    public async System.Threading.Tasks.Task<Result<TaskResponseModel>> CreateAndAssignTaskAsync(
        CreateTaskRequestModel request,
        CancellationToken cancellationToken = default)
    {
        var validation = validationPolicy.ValidateCreate(request);
        if (validation.IsFailure)
        {
            return Result<TaskResponseModel>.Failure(validation.Message);
        }

        var creator = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.CreatedBy, cancellationToken);
        if (creator is null)
        {
            return Result<TaskResponseModel>.Failure($"Creator user '{request.CreatedBy}' was not found.");
        }

        var assignee = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.AssignedTo, cancellationToken);
        if (assignee is null)
        {
            return Result<TaskResponseModel>.Failure($"Assigned user '{request.AssignedTo}' was not found.");
        }

        // 1. Save Task
        var taskEntity = new TblTask
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            CreatedBy = creator.Id,
            AssignedTo = assignee.Id,
            Status = "Assigned",
            CreatedAt = DateTime.UtcNow
        };

        await dbContext.Tasks.AddAsync(taskEntity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        // 2. Save Notification History to SQLite
        var notificationTitle = "New Task Assigned";
        var notificationBody = $"{creator.Name} assigned you a task: {taskEntity.Title}";

        var savedNotification = await notificationService.SaveNotificationAsync(
            new CreateNotificationRequestModel(
                assignee.Id,
                taskEntity.Id,
                notificationTitle,
                notificationBody),
            cancellationToken);

        // 3. Publish TaskAssignedNotificationEvent via MediatR
        if (savedNotification.IsSuccess && savedNotification.Data is not null)
        {
            await publisher.Publish(
                new TaskAssignedNotificationEvent(
                    savedNotification.Data.Id,
                    taskEntity.Id,
                    assignee.Id,
                    assignee.DeviceToken,
                    notificationTitle,
                    notificationBody),
                cancellationToken);
        }

        var response = new TaskResponseModel(
            taskEntity.Id,
            taskEntity.Title,
            taskEntity.Description,
            creator.Id,
            creator.Name,
            assignee.Id,
            assignee.Name,
            taskEntity.Status,
            taskEntity.CreatedAt);

        return Result<TaskResponseModel>.Success(response, "Task created and assigned successfully.");
    }
}
