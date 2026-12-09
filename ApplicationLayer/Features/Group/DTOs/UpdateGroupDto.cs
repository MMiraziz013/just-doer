namespace ApplicationLayer.Features.Group.DTOs;

public class UpdateGroupDto
{
    public Guid GroupId { get; set; }
    public string? Title { get; set; } = string.Empty;
}