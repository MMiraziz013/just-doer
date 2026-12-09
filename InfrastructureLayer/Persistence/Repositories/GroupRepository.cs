using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.Group.DTOs;
using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Persistence.Repositories;

public class GroupRepository(IDataContext dataContext) : IGroupRepository
{
    public async Task<Group?> GetGroupByIdAsync(Guid groupId)
    {
        var group = await dataContext.Groups
            .Include(g=> g.Creator)
            .FirstOrDefaultAsync(g=> g.Id == groupId);
        return group;
    }

    public async Task<ICollection<Group>> GetGroupsByUserIdAsync(Guid userId)
    {
        var groups = await dataContext.Groups
            .Where(g => g.CreatedById == userId)
            .Include(g => g.Creator)
            .ToListAsync<Group>();

        return groups;
    }

    public async Task<ICollection<Group>> GetGroupsAsync()
    {
        var groups = await dataContext.Groups
            .Include(g => g.Creator)
            .ToListAsync<Group>();

        return groups;
    }

    // In your Repository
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
        return isDeleted > 0;
    }

    public async Task<bool> Exists(string title)
    {
        return await dataContext.Groups.AnyAsync(g => g.Title == title);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await dataContext.SaveChangesAsync() > 0;
    }
}