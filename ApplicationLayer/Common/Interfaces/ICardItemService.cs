using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.CardItem.DTOs;
using DomainLayer.Enums;

namespace ApplicationLayer.Common.Interfaces;

public interface ICardItemService
{
    Task<Result<GetCardItemDto>> GetCardItemByIdAsync(Guid cardItemId);
    Task<Result<List<GetCardItemDto>>> GetCardItemsAsync();
    Task<Result<GetCardItemDto>> AddCardItemAsync(AddCardItemDto addCardItemDto);
    Task<Result<GetCardItemDto>> UpdateCardItemAsync(UpdateCardItemDto  updateCardItemDto);

    Task<Result<bool>> ChangeGroupAsync(Guid groupId, Guid cardItemId);
    Task<Result<bool>> RemoveCardItemAsync(Guid cardItemId);
    Task<Result<bool>> ChangeStatusAsync(Guid cardItemId, CardStatus cardStatus);
}