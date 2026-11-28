using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.User;

public class UserValidationPolicy
{
    public Result ValidateCreate(CreateUserRequestModel request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure("User name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Result.Failure("User email is required.");
        }

        return Result.Success();
    }

    public Result ValidateDeviceToken(UpdateDeviceTokenRequestModel request)
    {
        if (string.IsNullOrWhiteSpace(request.DeviceToken))
        {
            return Result.Failure("Device token is required.");
        }

        return Result.Success();
    }
}
