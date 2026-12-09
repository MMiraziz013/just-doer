using DomainLayer.Entities;

namespace ApplicationLayer.Features.Label.DTOs;

public class GetLabelDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Color { get; set; }
}