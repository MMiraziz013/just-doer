using ApplicationLayer.Features.Label.DTOs;
using ApplicationLayer.Features.User.DTOs;
using DomainLayer.Entities;
using DomainLayer.Enums;

namespace ApplicationLayer.Features.TaskItem.DTOs;

public class GetTaskItemDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CardId { get; set; }
    public bool IsCompleted { get; set; }
    public Priority Priority { get; set; }
    public DateTime? Deadline { get; set; }
    public GetUserDto? Author { get; set; }
    public ICollection<GetUserDto> Assignees { get; set; } = [];
    public ICollection<GetLabelDto> Labels { get; set; } = [];
    public string CreatedBy { get; set; } = string.Empty;
}
