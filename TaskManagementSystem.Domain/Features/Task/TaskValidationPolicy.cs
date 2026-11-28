using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.Task;

public class TaskValidationPolicy
{
    public Result ValidateCreate(CreateTaskRequestModel request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result.Failure("Task title is required.");
        }

        if (request.CreatedBy == Guid.Empty)
        {
            return Result.Failure("CreatedBy user ID is required.");
        }

        if (request.AssignedTo == Guid.Empty)
        {
            return Result.Failure("AssignedTo user ID is required.");
        }

        return Result.Success();
    }
}
