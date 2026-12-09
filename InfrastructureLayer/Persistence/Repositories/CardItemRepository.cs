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
            .Include(ci => ci.TaskItems).ThenInclude(t => t.Author)
            .Include(ci => ci.TaskItems).ThenInclude(t => t.Assignees)
            .Include(ci => ci.TaskItems).ThenInclude(t => t.Labels)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == cardItemId);
        return cardItem;
    }

    public async Task<List<CardItem>> GetCardItems()
    {
        var cardItems = await dataContext.CardItems
            .Include(ci=> ci.Creator)
            .Include(ci=>ci.Group)
            .ThenInclude(g=> g.Creator)
            .Include(ci => ci.TaskItems).ThenInclude(t => t.Author)
            .Include(ci => ci.TaskItems).ThenInclude(t => t.Assignees)
            .Include(ci => ci.TaskItems).ThenInclude(t => t.Labels)
            .AsSplitQuery()
            .OrderBy(ci => ci.Position)
            .ToListAsync();
        return cardItems;
    }

    public async Task<List<CardItem>> GetCardItemsByGroupIdAsync(Guid groupId)
    {
        return await dataContext.CardItems
            .Where(ci => ci.GroupId == groupId)
            .OrderBy(ci => ci.Position)
            .ThenBy(ci => ci.CreatedAt)
            .ToListAsync();
    }

    public async Task<int> GetNextPositionAsync(Guid groupId)
    {
        var max = await dataContext.CardItems
            .Where(ci => ci.GroupId == groupId)
            .MaxAsync(ci => (int?)ci.Position);

        return (max ?? -1) + 1;
    }

    public async Task<CardItem?> AddCardItem(CardItem addCardItem)
    {
        var added = await dataContext.CardItems.AddAsync(addCardItem);
        var isAdded =  await dataContext.SaveChangesAsync() > 0;

        return isAdded ? added.Entity : null;
    }

    public async Task<bool> UpdateCardItem(CardItem updateCardItem)
    {
        // The card is tracked (it was loaded through this context), so saving is enough.
        // Calling Update() here would mark the whole loaded graph (group, creator, tasks) as modified.
        return await dataContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> RemoveCardItem(Guid cardItemId)
    {
        var toRemove = await dataContext.CardItems
            .Where(c => c.Id == cardItemId)
            .FirstOrDefaultAsync();

        if (toRemove is null)
        {
            return false;
        }

        dataContext.CardItems.Remove(toRemove);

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
