using ApplicationLayer.Features.Label.DTOs;
using ApplicationLayer.Features.User.DTOs;
using DomainLayer.Entities;

namespace ApplicationLayer.Features.CardItem.DTOs;

/// <summary>
/// What a card shows on the board: no task details, only a summary of them.
/// </summary>
public class GetCardItemMinimalDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? Deadline { get; set; }
    public int Position { get; set; }
    public Guid GroupId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public int TaskCount { get; set; }
    public int CompletedTaskCount { get; set; }
    public ICollection<GetUserDto> Assignees { get; set; } = [];
    public ICollection<GetLabelDto> Labels { get; set; } = [];
}
