using ApplicationLayer.Common.Extensions;
using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.TaskItem.DTOs;

namespace ApplicationLayer.Features.TaskItem;

public class TaskItemService(
    ITaskItemRepository taskItemRepository,
    ICardItemRepository cardItemRepository,
    IUserRepository userRepository,
    ILabelRepository labelRepository,
    ICurrentUserService currentUserService,
    IAutoMapper autoMapper) : ITaskItemService
{
    public async Task<Result<GetTaskItemDto>> GetTaskItemByIdAsync(Guid taskItemId)
    {
        var taskItem = await taskItemRepository.GetTaskItemByIdAsync(taskItemId);
        if (taskItem is null)
        {
            return Result.Failure<GetTaskItemDto>("Task not found");
        }

        return ToDto(taskItem);
    }

    public async Task<Result<GetTaskItemDto>> AddTaskItemAsync(AddTaskItemDto addTaskItemDto)
    {
        var authorId = currentUserService.UserId;
        if (authorId is null)
        {
            return Result.Failure<GetTaskItemDto>("Not logged in");
        }

        if (string.IsNullOrWhiteSpace(addTaskItemDto.Title))
        {
            return Result.Failure<GetTaskItemDto>("Title is required");
        }

        var card = await cardItemRepository.GetCardItemByIdAsync(addTaskItemDto.CardId);
        if (card is null)
        {
            return Result.Failure<GetTaskItemDto>("Card not found");
        }

        var assignees = await userRepository.GetUsersByIdsAsync(addTaskItemDto.AssigneeIds);
        var labels = await labelRepository.GetLabelsByIdsAsync(addTaskItemDto.LabelIds);

        var toAdd = new DomainLayer.Entities.TaskItem
        {
            Title = addTaskItemDto.Title.Trim(),
            Description = addTaskItemDto.Description,
            CardId = card.Id,
            AuthorId = authorId.Value,
            Priority = addTaskItemDto.Priority,
            Deadline = addTaskItemDto.Deadline.ToUtc(),
            Assignees = assignees,
            Labels = labels
        };

        var added = await taskItemRepository.AddTaskItemAsync(toAdd);
        if (added is null)
        {
            return Result.Failure<GetTaskItemDto>("Task could not be added");
        }

        // Reload so the author and the collections come back filled in
        return await GetTaskItemByIdAsync(added.Id);
    }

    public async Task<Result<GetTaskItemDto>> UpdateTaskItemAsync(UpdateTaskItemDto updateTaskItemDto)
    {
        var taskItem = await taskItemRepository.GetTaskItemByIdAsync(updateTaskItemDto.Id);
        if (taskItem is null)
        {
            return Result.Failure<GetTaskItemDto>("Task not found");
        }

        if (!string.IsNullOrWhiteSpace(updateTaskItemDto.Title))
        {
            taskItem.Title = updateTaskItemDto.Title.Trim();
        }

        if (updateTaskItemDto.Description is not null)
        {
            taskItem.Description = updateTaskItemDto.Description;
        }

        if (updateTaskItemDto.Priority is not null)
        {
            taskItem.Priority = updateTaskItemDto.Priority.Value;
        }

        if (updateTaskItemDto.ClearDeadline)
        {
            taskItem.Deadline = null;
        }
        else if (updateTaskItemDto.Deadline is not null)
        {
            taskItem.Deadline = updateTaskItemDto.Deadline.ToUtc();
        }

        await taskItemRepository.SaveChangesAsync();
        return ToDto(taskItem);
    }

    public async Task<Result<GetTaskItemDto>> ToggleCompletedAsync(Guid taskItemId)
    {
        var taskItem = await taskItemRepository.GetTaskItemByIdAsync(taskItemId);
        if (taskItem is null)
        {
            return Result.Failure<GetTaskItemDto>("Task not found");
        }

        taskItem.IsCompleted = !taskItem.IsCompleted;

        var isSaved = await taskItemRepository.SaveChangesAsync();
        if (!isSaved)
        {
            return Result.Failure<GetTaskItemDto>("Unable to change the status");
        }

        return ToDto(taskItem);
    }

    public async Task<Result<GetTaskItemDto>> SetAssigneesAsync(Guid taskItemId, List<Guid> userIds)
    {
        var taskItem = await taskItemRepository.GetTaskItemByIdAsync(taskItemId);
        if (taskItem is null)
        {
            return Result.Failure<GetTaskItemDto>("Task not found");
        }

        var users = await userRepository.GetUsersByIdsAsync(userIds);
        if (users.Count != userIds.Distinct().Count())
        {
            return Result.Failure<GetTaskItemDto>("One or more users were not found");
        }

        taskItem.Assignees.Clear();
        foreach (var user in users)
        {
            taskItem.Assignees.Add(user);
        }

        await taskItemRepository.SaveChangesAsync();
        return ToDto(taskItem);
    }

    public async Task<Result<GetTaskItemDto>> SetLabelsAsync(Guid taskItemId, List<Guid> labelIds)
    {
        var taskItem = await taskItemRepository.GetTaskItemByIdAsync(taskItemId);
        if (taskItem is null)
        {
            return Result.Failure<GetTaskItemDto>("Task not found");
        }

        var labels = await labelRepository.GetLabelsByIdsAsync(labelIds);
        if (labels.Count != labelIds.Distinct().Count())
        {
            return Result.Failure<GetTaskItemDto>("One or more labels were not found");
        }

        taskItem.Labels.Clear();
        foreach (var label in labels)
        {
            taskItem.Labels.Add(label);
        }

        await taskItemRepository.SaveChangesAsync();
        return ToDto(taskItem);
    }

    public async Task<Result<bool>> RemoveTaskItemAsync(Guid taskItemId)
    {
        var taskItem = await taskItemRepository.GetTaskItemByIdAsync(taskItemId);
        if (taskItem is null)
        {
            return Result.Failure<bool>("Task not found");
        }

        var isRemoved = await taskItemRepository.RemoveTaskItemAsync(taskItem);
        if (!isRemoved)
        {
            return Result.Failure<bool>("Task could not be removed");
        }

        return true;
    }

    private Result<GetTaskItemDto> ToDto(DomainLayer.Entities.TaskItem taskItem)
    {
        var dto = autoMapper.ToGetTaskItemDto(taskItem);
        if (dto is null)
        {
            return Result.Failure<GetTaskItemDto>("Task can't be handled");
        }

        return dto;
    }
}
