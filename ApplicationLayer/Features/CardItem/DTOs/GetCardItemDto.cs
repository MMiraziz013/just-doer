using ApplicationLayer.Features.Group.DTOs;
using ApplicationLayer.Features.TaskItem.DTOs;
using DomainLayer.Entities;

namespace ApplicationLayer.Features.CardItem.DTOs;

public class GetCardItemDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? Deadline { get; set; }
    public int Position { get; set; }
    public Guid GroupId { get; set; }
    public string Creator { get; set; } = null!;
    public ICollection<GetTaskItemDto> TaskItems { get; set; } = [];
    public GetGroupMinimalDto? Group { get; set; }
}
