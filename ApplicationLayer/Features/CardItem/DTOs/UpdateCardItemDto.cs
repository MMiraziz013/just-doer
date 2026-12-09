using DomainLayer.Entities;

namespace ApplicationLayer.Features.CardItem.DTOs;

public class UpdateCardItemDto
{
    public Guid Id { get; set; }
    public string? Title { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public DateTime? Deadline { get; set; }
}