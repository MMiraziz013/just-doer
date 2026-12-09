using DomainLayer.Enums;

namespace ApplicationLayer.Features.TaskItem.DTOs;

public class UpdateTaskItemDto
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public Priority? Priority { get; set; }
    public DateTime? Deadline { get; set; }
    /// <summary>Set to true to remove the deadline.</summary>
    public bool ClearDeadline { get; set; }
}
