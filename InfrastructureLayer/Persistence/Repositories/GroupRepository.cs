using ApplicationLayer.Common.Interfaces;
using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Persistence.Repositories;

public class GroupRepository(IDataContext dataContext) : IGroupRepository
{
    public async Task<Group?> GetGroupByIdAsync(Guid groupId)
    {
        var group = await WithBoardData(dataContext.Groups)
            .FirstOrDefaultAsync(g=> g.Id == groupId);
        return group;
    }

    public async Task<ICollection<Group>> GetGroupsByUserIdAsync(Guid userId)
    {
        var groups = await dataContext.Groups
            .Where(g => g.CreatedById == userId)
            .Include(g => g.Creator)
            .OrderBy(g => g.Position)
            .ToListAsync<Group>();

        return groups;
    }

    public async Task<ICollection<Group>> GetGroupsAsync()
    {
        var groups = await WithBoardData(dataContext.Groups)
            .OrderBy(g => g.Position)
            .ThenBy(g => g.CreatedAt)
            .ToListAsync<Group>();

        return groups;
    }

    public async Task<int> GetNextPositionAsync()
    {
        var max = await dataContext.Groups.MaxAsync(g => (int?)g.Position);
        return (max ?? -1) + 1;
    }

    public async Task<Group?> AddGroupAsync(Group group)
    {
        await dataContext.Groups.AddAsync(group);
        var savedCount = await dataContext.SaveChangesAsync();

        return savedCount > 0 ? group : null;
    }

    public async Task<bool> UpdateGroupAsync(Group group)
    {
        dataContext.Groups.Update(group);
        return await dataContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteGroupAsync(Guid groupId)
    {
        var group = await dataContext.Groups.FirstOrDefaultAsync(g => g.Id == groupId);
        if (group is null)
        {
            return false;
        }

        dataContext.Groups.Remove(group);
        var isDeleted = await dataContext.SaveChangesAsync();
        if (isDeleted == 0)
        {
            return false;
        }

        // Close the gap in column positions
        var remaining = await dataContext.Groups.OrderBy(g => g.Position).ToListAsync();
        for (var i = 0; i < remaining.Count; i++)
        {
            remaining[i].Position = i;
        }
        await dataContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Exists(string title)
    {
        return await dataContext.Groups.AnyAsync(g => g.Title == title);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await dataContext.SaveChangesAsync() > 0;
    }

    /// <summary>
    /// Everything the board needs: the group's creator, its cards and each card's tasks
    /// with assignees and labels (for the counters, avatars and label chips on the card face).
    /// </summary>
    private static IQueryable<Group> WithBoardData(IQueryable<Group> query) =>
        query
            .Include(g => g.Creator)
            .Include(g => g.CardItems).ThenInclude(ci => ci.Creator)
            .Include(g => g.CardItems).ThenInclude(ci => ci.TaskItems).ThenInclude(t => t.Assignees)
            .Include(g => g.CardItems).ThenInclude(ci => ci.TaskItems).ThenInclude(t => t.Labels)
            .AsSplitQuery();
}
