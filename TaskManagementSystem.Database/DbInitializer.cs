using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagementSystem.Database.AppDbContextModels;

namespace TaskManagementSystem.Database;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();

        if (await context.Users.AnyAsync())
        {
            return;
        }

        var aliceId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var bobId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var charlieId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        var users = new List<TblUser>
        {
            new()
            {
                Id = aliceId,
                Name = "Alice",
                Email = "alice@example.com",
                DeviceToken = "sample-fcm-token-alice",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = bobId,
                Name = "Bob",
                Email = "bob@example.com",
                DeviceToken = "sample-fcm-token-bob",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = charlieId,
                Name = "Charlie",
                Email = "charlie@example.com",
                DeviceToken = "sample-fcm-token-charlie",
                CreatedAt = DateTime.UtcNow
            }
        };

        var sampleTaskId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var tasks = new List<TblTask>
        {
            new()
            {
                Id = sampleTaskId,
                Title = "Setup Firebase Cloud Messaging",
                Description = "Verify FCM push notification delivery for assigned tasks.",
                CreatedBy = aliceId,
                AssignedTo = bobId,
                Status = "Assigned",
                CreatedAt = DateTime.UtcNow
            }
        };

        var notifications = new List<TblNotification>
        {
            new()
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                UserId = bobId,
                TaskId = sampleTaskId,
                Title = "New Task Assigned",
                Body = "Alice assigned you a task: Setup Firebase Cloud Messaging",
                IsSent = false,
                CreatedAt = DateTime.UtcNow
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.Tasks.AddRangeAsync(tasks);
        await context.Notifications.AddRangeAsync(notifications);
        await context.SaveChangesAsync();
    }
}
