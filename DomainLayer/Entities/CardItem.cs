namespace DomainLayer.Entities;

public class CardItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid GroupId { get; set; }
    public Guid CreatorId { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? Deadline { get; set; }
    public int Position { get; set; }

    public User Creator { get; set; } = null!;
    public ICollection<TaskItem> TaskItems { get; set; } = [];

    public Group Group { get; set; } = null!;
}
