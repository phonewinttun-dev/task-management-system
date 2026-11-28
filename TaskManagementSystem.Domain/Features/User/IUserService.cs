using TaskManagementSystem.Shared;

namespace TaskManagementSystem.Domain.Features.User;

public interface IUserService
{
    Task<Result<List<UserResponseModel>>> GetUsersAsync(CancellationToken cancellationToken = default);
    Task<Result<UserResponseModel>> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<UserResponseModel>> CreateUserAsync(CreateUserRequestModel request, CancellationToken cancellationToken = default);
    Task<Result<UserResponseModel>> UpdateDeviceTokenAsync(Guid id, UpdateDeviceTokenRequestModel request, CancellationToken cancellationToken = default);
}
