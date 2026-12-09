using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.CardItem.DTOs;

namespace ApplicationLayer.Common.Interfaces;

public interface ICardItemService
{
    Task<Result<GetCardItemDto>> GetCardItemByIdAsync(Guid cardItemId);
    Task<Result<List<GetCardItemDto>>> GetCardItemsAsync();
    Task<Result<GetCardItemDto>> AddCardItemAsync(AddCardItemDto addCardItemDto);
    Task<Result<GetCardItemDto>> UpdateCardItemAsync(UpdateCardItemDto  updateCardItemDto);

    Task<Result<bool>> MoveCardItemAsync(Guid cardItemId, MoveCardItemDto moveCardItemDto);
    Task<Result<bool>> RemoveCardItemAsync(Guid cardItemId);
    Task<Result<bool>> ToggleCompletedAsync(Guid cardItemId);
}
