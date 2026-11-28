using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.Task;

public interface ITaskService
{
    System.Threading.Tasks.Task<Result<List<TaskResponseModel>>> GetTasksAsync(CancellationToken cancellationToken = default);
    System.Threading.Tasks.Task<Result<TaskResponseModel>> CreateAndAssignTaskAsync(
        CreateTaskRequestModel request,
        CancellationToken cancellationToken = default);
}
