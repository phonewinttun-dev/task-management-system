using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Database.AppDbContextModels;
using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.User;

public class UserService(
    AppDbContext dbContext,
    UserValidationPolicy validationPolicy) : IUserService
{
    public async Task<Result<List<UserResponseModel>>> GetUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await dbContext.Users
            .AsNoTracking()
            .OrderBy(u => u.Name)
            .Select(u => new UserResponseModel(u.Id, u.Name, u.Email, u.DeviceToken, u.CreatedAt))
            .ToListAsync(cancellationToken);

        return Result<List<UserResponseModel>>.Success(users);
    }

    public async Task<Result<UserResponseModel>> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        if (user is null)
        {
            return Result<UserResponseModel>.Failure($"User with ID '{id}' was not found.");
        }

        return Result<UserResponseModel>.Success(
            new UserResponseModel(user.Id, user.Name, user.Email, user.DeviceToken, user.CreatedAt));
    }

    public async Task<Result<UserResponseModel>> CreateUserAsync(CreateUserRequestModel request, CancellationToken cancellationToken = default)
    {
        var validation = validationPolicy.ValidateCreate(request);
        if (validation.IsFailure)
        {
            return Result<UserResponseModel>.Failure(validation.Message);
        }

        var user = new TblUser
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            DeviceToken = string.IsNullOrWhiteSpace(request.DeviceToken) ? null : request.DeviceToken.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await dbContext.Users.AddAsync(user, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<UserResponseModel>.Success(
            new UserResponseModel(user.Id, user.Name, user.Email, user.DeviceToken, user.CreatedAt),
            "User created successfully.");
    }

    public async Task<Result<UserResponseModel>> UpdateDeviceTokenAsync(
        Guid id,
        UpdateDeviceTokenRequestModel request,
        CancellationToken cancellationToken = default)
    {
        var validation = validationPolicy.ValidateDeviceToken(request);
        if (validation.IsFailure)
        {
            return Result<UserResponseModel>.Failure(validation.Message);
        }

        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user is null)
        {
            return Result<UserResponseModel>.Failure($"User with ID '{id}' was not found.");
        }

        user.DeviceToken = request.DeviceToken.Trim();
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<UserResponseModel>.Success(
            new UserResponseModel(user.Id, user.Name, user.Email, user.DeviceToken, user.CreatedAt),
            "Device token updated successfully.");
    }
}
