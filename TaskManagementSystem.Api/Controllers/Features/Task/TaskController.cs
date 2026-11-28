using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Domain.Features.Task;

namespace TaskManagementSystem.Api.Controllers.Features.Task;

[Route("api/[controller]")]
[ApiController]
public class TaskController(ITaskService taskService) : ControllerBase
{
    [HttpGet]
    public async System.Threading.Tasks.Task<IActionResult> GetTasks(CancellationToken cancellationToken)
    {
        var result = await taskService.GetTasksAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async System.Threading.Tasks.Task<IActionResult> CreateAndAssignTask(
        [FromBody] CreateTaskRequestModel request,
        CancellationToken cancellationToken)
    {
        var result = await taskService.CreateAndAssignTaskAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
