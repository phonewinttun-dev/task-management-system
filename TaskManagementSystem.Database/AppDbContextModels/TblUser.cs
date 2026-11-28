namespace TaskManagementSystem.Database.AppDbContextModels;

public class TblUser
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? DeviceToken { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
