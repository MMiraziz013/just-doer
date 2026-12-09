using ApplicationLayer.Common.Interfaces;
using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Persistence.Repositories;

public class CardItemRepository(IDataContext dataContext) : ICardItemRepository
{
    public async Task<CardItem?> GetCardItemByIdAsync(Guid cardItemId)
    {
        var cardItem = await dataContext.CardItems
            .Include(ci=> ci.Group)
            .ThenInclude(g=> g.Creator)
            .Include(ci=> ci.Creator)
            .FirstOrDefaultAsync(c => c.Id == cardItemId);
        return cardItem;
    }

    public async Task<List<CardItem>> GetCardItems()
    {
        var cardItems = await dataContext.CardItems
            .Include(ci=> ci.Creator)
            .Include(ci=>ci.Group)
            .ThenInclude(g=> g.Creator)
            .ToListAsync();
        return cardItems;
    }

    public async Task<CardItem?> AddCardItem(CardItem addCardItem)
    {
        var added = await dataContext.CardItems.AddAsync(addCardItem);
        var isAdded =  await dataContext.SaveChangesAsync() > 0;

        return isAdded ? added.Entity : null;
    }

    public async Task<bool> UpdateCardItem(CardItem updateCardItem)
    {
        dataContext.CardItems.Update(updateCardItem);
        return await dataContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveCardItem(Guid cardItemId)
    {
        var toRemove = await dataContext.CardItems
            .Where(c => c.Id == cardItemId)
            .FirstOrDefaultAsync();

        dataContext.CardItems.Remove(toRemove!);

        var isDeleted = await dataContext.SaveChangesAsync() > 0;
        return isDeleted;
    }

    public async Task<bool> Exists(string title)
    {
        return await dataContext.CardItems.AnyAsync(ci => ci.Title == title);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await dataContext.SaveChangesAsync() > 0;
    }
}