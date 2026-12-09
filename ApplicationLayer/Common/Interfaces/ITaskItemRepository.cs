using DomainLayer.Entities;

namespace ApplicationLayer.Common.Interfaces;

public interface ITaskItemRepository
{
    Task<TaskItem?> GetTaskItemByIdAsync(Guid taskItemId);
    Task<TaskItem?> AddTaskItemAsync(TaskItem taskItem);
    Task<bool> RemoveTaskItemAsync(TaskItem taskItem);
    Task<bool> SaveChangesAsync();
}
