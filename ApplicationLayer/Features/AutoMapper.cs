using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Features.CardItem.DTOs;
using ApplicationLayer.Features.Group.DTOs;
using ApplicationLayer.Features.Label.DTOs;
using ApplicationLayer.Features.TaskItem.DTOs;
using ApplicationLayer.Features.User.DTOs;

namespace ApplicationLayer.Features;

public class AutoMapper : IAutoMapper
{
    public GetUserDto? ToGetUserDto(DomainLayer.Entities.User user)
    {
        var userDto = new GetUserDto
        {
            Id = user.Id,
            Username = user.Username
        };

        return userDto;
    }

    public GetGroupDto? ToGetGroupDto(DomainLayer.Entities.Group group)
    {
        var groupDto = new GetGroupDto
        {
            Id = group.Id,
            CreatedAt = group.CreatedAt,
            UpdatedAt = group.UpdatedAt,
            Title = group.Title,
            Position = group.Position,
            CardItemsMinimal = group.CardItems
                .OrderBy(ci => ci.Position)
                .Select(ToGetCardItemMinimalDto)
                .ToList()!,
            CreatedBy = group.Creator?.Username ?? string.Empty
        };

        return groupDto;
    }

    public GetGroupMinimalDto? ToGetGroupMinimalDto(DomainLayer.Entities.Group group)
    {
        var getGroupMinimalDto = new GetGroupMinimalDto
        {
            Id = group.Id,
            CreatedAt = group.CreatedAt,
            UpdatedAt = group.UpdatedAt,
            Title = group.Title,
            Position = group.Position,
            CreatedBy = group.Creator?.Username ?? string.Empty
        };

        return getGroupMinimalDto;
    }

    public GetCardItemDto? ToGetCardItemDto(DomainLayer.Entities.CardItem card)
    {
        var cardItemDto = new GetCardItemDto
        {
            Id = card.Id,
            CreatedAt = card.CreatedAt,
            UpdatedAt = card.UpdatedAt,
            Title = card.Title,
            Description = card.Description,
            IsCompleted = card.IsCompleted,
            Deadline = card.Deadline,
            Position = card.Position,
            GroupId = card.GroupId,
            TaskItems = card.TaskItems
                .OrderBy(t => t.CreatedAt)
                .Select(ToGetTaskItemDto)
                .ToList()!,
            Group = card.Group is null ? null : ToGetGroupMinimalDto(card.Group),
            Creator = card.Creator?.Username ?? string.Empty
        };

        return cardItemDto;
    }

    public GetCardItemMinimalDto? ToGetCardItemMinimalDto(DomainLayer.Entities.CardItem card)
    {
        var dto = new GetCardItemMinimalDto
        {
            Id = card.Id,
            CreatedAt = card.CreatedAt,
            UpdatedAt = card.UpdatedAt,
            Title = card.Title,
            Description = card.Description,
            IsCompleted = card.IsCompleted,
            Deadline = card.Deadline,
            Position = card.Position,
            GroupId = card.GroupId,
            CreatedBy = card.Creator?.Username ?? string.Empty,
            TaskCount = card.TaskItems.Count,
            CompletedTaskCount = card.TaskItems.Count(t => t.IsCompleted),
            // Everyone assigned to any task of the card, shown as avatars on the card face
            Assignees = card.TaskItems
                .SelectMany(t => t.Assignees)
                .DistinctBy(u => u.Id)
                .Select(ToGetUserDto)
                .ToList()!,
            Labels = card.TaskItems
                .SelectMany(t => t.Labels)
                .DistinctBy(l => l.Id)
                .Select(ToGetLabelDto)
                .ToList()!
        };

        return dto;
    }

    public GetTaskItemDto? ToGetTaskItemDto(DomainLayer.Entities.TaskItem taskItem)
    {
        var dto = new GetTaskItemDto
        {
            Id = taskItem.Id,
            CreatedAt = taskItem.CreatedAt,
            UpdatedAt = taskItem.UpdatedAt,
            Title = taskItem.Title,
            Description = taskItem.Description,
            CardId = taskItem.CardId,
            IsCompleted = taskItem.IsCompleted,
            Priority = taskItem.Priority,
            Deadline = taskItem.Deadline,
            Author = taskItem.Author is null ? null : ToGetUserDto(taskItem.Author),
            Assignees = taskItem.Assignees.Select(ToGetUserDto).ToList()!,
            Labels = taskItem.Labels.Select(ToGetLabelDto).ToList()!,
            CreatedBy = taskItem.Author?.Username ?? string.Empty
        };

        return dto;
    }

    public GetTaskItemMinimalDto? ToGetTaskItemMinimalDto(DomainLayer.Entities.TaskItem taskItem)
    {
        var dto = new GetTaskItemMinimalDto
        {
            Id = taskItem.Id,
            CreatedAt = taskItem.CreatedAt,
            UpdatedAt = taskItem.UpdatedAt,
            Title = taskItem.Title,
            IsCompleted = taskItem.IsCompleted,
            Priority = taskItem.Priority,
            Deadline = taskItem.Deadline,
            Assignees = taskItem.Assignees.Select(ToGetUserDto).ToList()!,
            Labels = taskItem.Labels.Select(ToGetLabelDto).ToList()!
        };

        return dto;
    }

    public GetLabelDto? ToGetLabelDto(DomainLayer.Entities.Label label)
    {
        var dto = new GetLabelDto
        {
            Id = label.Id,
            CreatedAt = label.CreatedAt,
            UpdatedAt = label.UpdatedAt,
            Title = label.Title,
            Color = label.Color
        };

        return dto;
    }

}
