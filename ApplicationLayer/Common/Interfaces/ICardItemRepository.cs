using ApplicationLayer.Features.CardItem.DTOs;
using DomainLayer.Entities;

namespace ApplicationLayer.Common.Interfaces;

public interface ICardItemRepository
{
    Task<CardItem?> GetCardItemByIdAsync(Guid cardItemId);
    Task<List<CardItem>> GetCardItems();
    Task<CardItem?> AddCardItem(CardItem addCardItemDto);
    Task<bool> UpdateCardItem(CardItem updateCardItemDto);
    Task<bool> RemoveCardItem(Guid cardItemId);

    Task<bool> Exists(string title);
    Task<bool> SaveChangesAsync();
}