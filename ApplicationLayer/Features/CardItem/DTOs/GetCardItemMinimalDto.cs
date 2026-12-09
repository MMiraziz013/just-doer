using DomainLayer.Entities;

namespace ApplicationLayer.Features.CardItem.DTOs;

public class GetCardItemMinimalDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? Deadline { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

}