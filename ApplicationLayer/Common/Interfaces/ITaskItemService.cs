using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.TaskItem.DTOs;

namespace ApplicationLayer.Common.Interfaces;

public interface ITaskItemService
{
    Task<Result<GetTaskItemDto>> GetTaskItemByIdAsync(Guid taskItemId);
    Task<Result<GetTaskItemDto>> AddTaskItemAsync(AddTaskItemDto addTaskItemDto);
    Task<Result<GetTaskItemDto>> UpdateTaskItemAsync(UpdateTaskItemDto updateTaskItemDto);
    Task<Result<GetTaskItemDto>> ToggleCompletedAsync(Guid taskItemId);
    Task<Result<GetTaskItemDto>> SetAssigneesAsync(Guid taskItemId, List<Guid> userIds);
    Task<Result<GetTaskItemDto>> SetLabelsAsync(Guid taskItemId, List<Guid> labelIds);
    Task<Result<bool>> RemoveTaskItemAsync(Guid taskItemId);
}
