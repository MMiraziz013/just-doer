using ApplicationLayer.Common.Interfaces;
using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Persistence.Repositories;

public class TaskItemRepository(IDataContext dataContext) : ITaskItemRepository
{
    public async Task<TaskItem?> GetTaskItemByIdAsync(Guid taskItemId)
    {
        return await dataContext.TaskItems
            .Include(t => t.Author)
            .Include(t => t.Assignees)
            .Include(t => t.Labels)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == taskItemId);
    }

    public async Task<TaskItem?> AddTaskItemAsync(TaskItem taskItem)
    {
        await dataContext.TaskItems.AddAsync(taskItem);
        var isAdded = await dataContext.SaveChangesAsync() > 0;
        return isAdded ? taskItem : null;
    }

    public async Task<bool> RemoveTaskItemAsync(TaskItem taskItem)
    {
        dataContext.TaskItems.Remove(taskItem);
        return await dataContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await dataContext.SaveChangesAsync() > 0;
    }
}
