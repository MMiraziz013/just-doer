using ApplicationLayer.Features.Label.DTOs;
using ApplicationLayer.Features.User.DTOs;
using DomainLayer.Entities;
using DomainLayer.Enums;
using Label = System.Reflection.Emit.Label;

namespace ApplicationLayer.Features.TaskItem.DTOs;

public class GetTaskItemMinimalDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public Guid LabelId { get; set; }
    public Priority Priority { get; set; }
    public DateTime? Deadline { get; set; }
    public Guid? AssigneeId { get; set; }

    public required GetUserDto Author { get; set; }
    public ICollection<GetUserDto> Assignees { get; set; } = [];

    public ICollection<GetLabelDto> Labels { get; set; } = [];

    public string CreatedBy { get; set; } = string.Empty;
}