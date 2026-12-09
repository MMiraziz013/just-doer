using DomainLayer.Entities;

namespace ApplicationLayer.Features.Group.DTOs;

public class GetUpdatedGroupDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
}