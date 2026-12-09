using DomainLayer.Enums;

namespace ApplicationLayer.Features.TaskItem.DTOs;

public class AddTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid CardId { get; set; }
    public Priority Priority { get; set; } = Priority.Low;
    public DateTime? Deadline { get; set; }
    public List<Guid> AssigneeIds { get; set; } = [];
    public List<Guid> LabelIds { get; set; } = [];
}
