using DomainLayer.Enums;

namespace DomainLayer.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CardId { get; set; }
    public Guid LabelId { get; set; }

    public Guid AuthorId { get; set; }
    public bool IsCompleted { get; set; } = false;

    public Priority Priority { get; set; } = Priority.Low;
    public DateTime? Deadline { get; set; }
    public Guid? AssigneeId { get; set; }

    public CardItem? CardItem { get; set; }
    public required User Author { get; set; } = null!;
    public ICollection<User> Assignees { get; set; } = new  List<User>();
    public ICollection<Label> Labels { get; set; } = new  List<Label>();
}