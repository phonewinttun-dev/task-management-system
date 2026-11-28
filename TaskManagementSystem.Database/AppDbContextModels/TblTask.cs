namespace TaskManagementSystem.Database.AppDbContextModels;

public class TblTask
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CreatedBy { get; set; }
    public Guid AssignedTo { get; set; }
    public string Status { get; set; } = "Assigned";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
