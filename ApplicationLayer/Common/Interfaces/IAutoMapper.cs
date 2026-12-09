using ApplicationLayer.Features.CardItem.DTOs;
using ApplicationLayer.Features.Group.DTOs;
using ApplicationLayer.Features.TaskItem.DTOs;
using ApplicationLayer.Features.User.DTOs;
using DomainLayer.Entities;

namespace ApplicationLayer.Common.Interfaces;

public interface IAutoMapper
{

    public GetUserDto? ToGetUserDto(User user);

    #region Group

    GetGroupMinimalDto? ToGetGroupMinimalDto(Group group);
    #endregion

    #region Card Item
    GetCardItemDto? ToGetCardItemDto(CardItem card);
    GetCardItemMinimalDto? ToGetCardItemMinimalDto(CardItem card);

    #endregion

    #region TaskItem
    GetTaskItemDto? ToGetTaskItemDto(TaskItem taskItem);
    GetTaskItemMinimalDto? ToGetTaskItemMinimalDto(TaskItem taskItem);
    #endregion
}