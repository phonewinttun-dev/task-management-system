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

        var koLynnId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var koTheinId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var maHninId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var koPhoneId = Guid.Parse("44444444-4444-4444-4444-444444444444");
        var maChanId = Guid.Parse("55555555-5555-5555-5555-555555555555");

        var users = new List<TblUser>
        {
            new()
            {
                Id = koLynnId,
                Name = "Ko Lynn",
                Email = "kolynn@example.com",
                DeviceToken = "sample-fcm-token-ko-lynn",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = koTheinId,
                Name = "Ko Thein",
                Email = "kothein@example.com",
                DeviceToken = "sample-fcm-token-ko-thein",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = maHninId,
                Name = "Ma Hnin",
                Email = "mahnin@example.com",
                DeviceToken = "sample-fcm-token-ma-hnin",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = koPhoneId,
                Name = "Ko Phone",
                Email = "kophone@example.com",
                DeviceToken = "sample-fcm-token-ko-phone",
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                Id = maChanId,
                Name = "Ma Chan",
                Email = "machan@example.com",
                DeviceToken = "sample-fcm-token-ma-chan",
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
                CreatedBy = koLynnId,
                AssignedTo = koTheinId,
                Status = "Assigned",
                CreatedAt = DateTime.UtcNow
            }
        };

        var notifications = new List<TblNotification>
        {
            new()
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                UserId = koTheinId,
                TaskId = sampleTaskId,
                Title = "New Task Assigned",
                Body = "Ko Lynn assigned you a task: Setup Firebase Cloud Messaging",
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
