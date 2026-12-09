using DomainLayer.Entities;

namespace ApplicationLayer.Features.Group.DTOs;

public class GetGroupMinimalDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public int Position { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}
