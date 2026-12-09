namespace ApplicationLayer.Features.CardItem.DTOs;

public class UpdateCardItemDto
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime? Deadline { get; set; }
    /// <summary>Set to true to remove the deadline.</summary>
    public bool ClearDeadline { get; set; }
    public bool? IsCompleted { get; set; }
}
