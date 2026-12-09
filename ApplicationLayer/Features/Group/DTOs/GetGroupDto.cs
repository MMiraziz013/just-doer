using ApplicationLayer.Features.CardItem.DTOs;
using DomainLayer.Entities;

namespace ApplicationLayer.Features.Group.DTOs;

public class GetGroupDto : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public int Position { get; set; }
    public ICollection<GetCardItemMinimalDto> CardItemsMinimal { get; set; } = [];
    public string CreatedBy { get; set; } = string.Empty;
}
