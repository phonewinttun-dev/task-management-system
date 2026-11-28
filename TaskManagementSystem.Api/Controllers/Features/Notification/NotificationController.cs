using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Domain.Features.Notification;

namespace TaskManagementSystem.Api.Controllers.Features.Notification;

[Route("api/[controller]")]
[ApiController]
public class NotificationController(INotificationService notificationService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetNotifications(
        [FromQuery] Guid? userId,
        CancellationToken cancellationToken)
    {
        var result = await notificationService.GetNotificationsAsync(userId, cancellationToken);
        return Ok(result);
    }
}
