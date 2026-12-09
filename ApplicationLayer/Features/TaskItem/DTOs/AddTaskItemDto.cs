using ApplicationLayer.Features.Label.DTOs;
using ApplicationLayer.Features.User.DTOs;
using DomainLayer.Enums;

namespace ApplicationLayer.Features.TaskItem.DTOs;

public class AddTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CardId { get; set; }
    public Guid? LabelId { get; set; }

    public Guid AuthorId { get; set; }
    public bool IsCompleted { get; set; } = false;

    public Priority Priority { get; set; } = Priority.Low;
    public DateTime? Deadline { get; set; }
    public Guid? AssigneeId { get; set; }

    public string Author { get; set; } = null!;
}