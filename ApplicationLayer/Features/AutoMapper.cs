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

    public GetGroupMinimalDto? ToGetGroupMinimalDto(DomainLayer.Entities.Group group)
    {
        var getGroupMinimalDto = new GetGroupMinimalDto
        {
            Id = group.Id,
            CreatedAt = group.CreatedAt,
            UpdatedAt = group.UpdatedAt,
            Title = group.Title,
            CreatedBy = group.Creator.Username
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
            TaskItems = card.TaskItems.Select(t=> ToGetTaskItemDto(t)).ToList()!,
            Group = ToGetGroupMinimalDto(card.Group),
            Creator = card.Creator.Username
        };

        return cardItemDto;
    }

    public GetCardItemMinimalDto? ToGetCardItemMinimalDto(DomainLayer.Entities.CardItem card)
    {
        throw new NotImplementedException();
    }

    public GetTaskItemDto? ToGetTaskItemDto(DomainLayer.Entities.TaskItem taskItem)
    {
        var dto = new GetTaskItemDto
        {
            Title = taskItem.Title,
            Description = taskItem.Description,
            CardId = taskItem.CardId,
            IsCompleted = taskItem.IsCompleted,
            LabelId = taskItem.LabelId,
            Priority = taskItem.Priority,
            Deadline = taskItem.Deadline,
            AssigneeId = taskItem.AssigneeId,
            CardItem = taskItem.CardItem is null  ? null : ToGetCardItemDto(taskItem.CardItem),
            Author = ToGetUserDto(taskItem.Author)!,
            Assignees = taskItem.Assignees.Select(ToGetUserDto).ToList()!,
            Labels = taskItem.Labels.Select(ToGetLabelDto).ToList()!,
            CreatedBy = taskItem.Author.Username
        };

        return dto;
    }

    public GetTaskItemMinimalDto? ToGetTaskItemMinimalDto(DomainLayer.Entities.TaskItem taskItem)
    {
        throw new NotImplementedException();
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