using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.Group.DTOs;
using DomainLayer.Entities;

namespace ApplicationLayer.Common.Interfaces;

public interface IGroupRepository
{
    Task<Group?> GetGroupByIdAsync(Guid groupId);
    Task<ICollection<Group>> GetGroupsByUserIdAsync(Guid userId);
    Task<ICollection<Group>> GetGroupsAsync();
    Task<Group?> AddGroupAsync(Group addGroupDto);
    Task<bool> UpdateGroupAsync(Group updateGroup);
    Task<bool> DeleteGroupAsync(Guid groupId);

    Task<bool> Exists(string title);
    Task<bool> SaveChangesAsync();
}