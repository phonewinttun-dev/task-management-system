namespace TaskManagementSystem.Domain.Features.User;

public record UserResponseModel(
    Guid Id,
    string Name,
    string Email,
    string? DeviceToken,
    DateTime CreatedAt);

public record CreateUserRequestModel(
    string Name,
    string Email,
    string? DeviceToken);

public record UpdateDeviceTokenRequestModel(
    string DeviceToken);
