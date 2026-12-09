using DomainLayer.Enums;

namespace DomainLayer.Entities;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;
    public bool IsActive { get; set; }
    public ICollection<TaskItem> CreatedTasks { get; set; } = new List<TaskItem>();
    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
    public ICollection<CardItem> CreatedCards { get; set; } = new List<CardItem>();
    public ICollection<Group> CreatedGroups { get; set; } = new List<Group>();
}