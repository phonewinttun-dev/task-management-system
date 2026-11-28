namespace TaskManagementSystem.Domain.Features.Task;

public record CreateTaskRequestModel(
    string Title,
    string? Description,
    Guid CreatedBy,
    Guid AssignedTo);

public record TaskResponseModel(
    Guid Id,
    string Title,
    string? Description,
    Guid CreatedBy,
    string CreatedByName,
    Guid AssignedTo,
    string AssignedToName,
    string Status,
    DateTime CreatedAt);
