using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagementSystem.Database.AppDbContextModels;
using TaskManagementSystem.Domain.Features.Notification;
using TaskManagementSystem.Domain.Features.Task;
using TaskManagementSystem.Domain.Features.User;

namespace TaskManagementSystem.Domain;

public static class FeatureManager
{
    public static IServiceCollection AddDomainFeatures(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Data Source=TaskManagement.db";

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(FeatureManager).Assembly));

        InitializeFirebase(configuration);

        services.AddScoped<UserValidationPolicy>();
        services.AddScoped<IUserService, UserService>();

        services.AddScoped<TaskValidationPolicy>();
        services.AddScoped<ITaskService, TaskService>();

        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationSender, NotificationSender>();

        return services;
    }

    private static void InitializeFirebase(IConfiguration configuration)
    {
        if (FirebaseApp.DefaultInstance is not null)
        {
            return;
        }

        var configuredPath = configuration["Firebase:ServiceAccountPath"] ?? "serviceAccountKey.json";
        var resolvedPath = ResolveServiceAccountPath(configuredPath);

        if (resolvedPath is null)
        {
            return;
        }

        FirebaseApp.Create(new AppOptions
        {
            Credential = GoogleCredential.FromFile(resolvedPath)
        });
    }

    private static string? ResolveServiceAccountPath(string configuredPath)
    {
        if (Path.IsPathRooted(configuredPath) && File.Exists(configuredPath))
        {
            return configuredPath;
        }

        var candidates = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), configuredPath),
            Path.Combine(AppContext.BaseDirectory, configuredPath),
            Path.Combine(Directory.GetCurrentDirectory(), "TaskManagementSystem.Api", configuredPath)
        };

        return candidates.FirstOrDefault(File.Exists);
    }
}
