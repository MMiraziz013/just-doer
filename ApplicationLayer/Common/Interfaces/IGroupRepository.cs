using DomainLayer.Entities;

namespace ApplicationLayer.Common.Interfaces;

public interface IGroupRepository
{
    Task<Group?> GetGroupByIdAsync(Guid groupId);
    Task<ICollection<Group>> GetGroupsByUserIdAsync(Guid userId);

    /// <summary>
    /// All groups ordered by position, with their cards (ordered) and the cards' tasks.
    /// </summary>
    Task<ICollection<Group>> GetGroupsAsync();
    Task<int> GetNextPositionAsync();
    Task<Group?> AddGroupAsync(Group addGroupDto);
    Task<bool> UpdateGroupAsync(Group updateGroup);
    Task<bool> DeleteGroupAsync(Guid groupId);

    Task<bool> Exists(string title);
    Task<bool> SaveChangesAsync();
}
