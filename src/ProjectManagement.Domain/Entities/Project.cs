using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public int OwnerId { get; set; }
    public User? Owner { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
