using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.CardItem.DTOs;
using ApplicationLayer.Features.Group.DTOs;

namespace ApplicationLayer.Common.Interfaces;

public interface IGroupService
{
    Task<Result<GetGroupDto>> GetGroupByIdAsync(Guid groupId);
    Task<Result<ICollection<GetGroupDto>>> GetGroupsAsync();
    Task<Result<GetGroupDto>> AddGroupAsync(AddGroupDto addGroupDto);
    Task<Result<GetUpdatedGroupDto>> UpdateGroupAsync(UpdateGroupDto updateGroup);
    Task<Result<bool>> DeleteGroupAsync(Guid groupId);
}