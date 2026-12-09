using ApplicationLayer.Features.CardItem.DTOs;
using ApplicationLayer.Features.Label.DTOs;
using ApplicationLayer.Features.User.DTOs;
using DomainLayer.Entities;
using DomainLayer.Enums;

namespace ApplicationLayer.Features.TaskItem.DTOs;

public class GetTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid? CardId { get; set; }
    public bool IsCompleted { get; set; } = false;
    public Guid LabelId { get; set; }
    public Priority Priority { get; set; }
    public DateTime? Deadline { get; set; }
    public Guid? AssigneeId { get; set; }

    public GetCardItemDto? CardItem { get; set; }

    public required GetUserDto Author { get; set; }
    public ICollection<GetUserDto> Assignees { get; set; } = [];

    //TODO: Check if we need label DTO,or is it too much to have a dto for small entity like label as well
    public ICollection<GetLabelDto> Labels { get; set; } = [];

    public string CreatedBy { get; set; } = string.Empty;
}