using DomainLayer.Entities;

namespace ApplicationLayer.Features.CardItem.DTOs;

public class AddCardItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid GroupId { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? Deadline { get; set; }
}