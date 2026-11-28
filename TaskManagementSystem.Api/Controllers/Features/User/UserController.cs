using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Domain.Features.User;

namespace TaskManagementSystem.Api.Controllers.Features.User;

[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var result = await userService.GetUsersAsync(cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken cancellationToken)
    {
        var result = await userService.GetUserByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserRequestModel request,
        CancellationToken cancellationToken)
    {
        var result = await userService.CreateUserAsync(request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:guid}/device-token")]
    public async Task<IActionResult> UpdateDeviceToken(
        Guid id,
        [FromBody] UpdateDeviceTokenRequestModel request,
        CancellationToken cancellationToken)
    {
        var result = await userService.UpdateDeviceTokenAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
