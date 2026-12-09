using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.Group.DTOs;

namespace ApplicationLayer.Features.Group;

public class GroupService(IGroupRepository groupRepository,
    ICurrentUserService currentUserService,
    IAutoMapper autoMapper) : IGroupService
{
    public async Task<Result<GetGroupDto>> GetGroupByIdAsync(Guid groupId)
    {
        var group = await groupRepository.GetGroupByIdAsync(groupId);
        if (group == null)
        {
            return Result.Failure<GetGroupDto>("Group not found");
        }

        var groupDto = autoMapper.ToGetGroupDto(group);
        if (groupDto is null)
        {
            return Result.Failure<GetGroupDto>("Group can't be handled");
        }

        return groupDto;
    }

    public async Task<Result<ICollection<GetGroupDto>>> GetGroupsAsync()
    {
        var groups = await groupRepository.GetGroupsAsync();
        var groupDtos = groups
            .OrderBy(g => g.Position)
            .Select(g => autoMapper.ToGetGroupDto(g)!)
            .ToList();

        return groupDtos;
    }

    public async Task<Result<GetGroupDto>> AddGroupAsync(AddGroupDto groupInput)
    {
        var creatorId = currentUserService.UserId;
        var username = currentUserService.Username;

        if (creatorId is null || username is null)
        {
            return Result.Failure<GetGroupDto>("Not logged in");
        }

        if (string.IsNullOrWhiteSpace(groupInput.Title))
        {
            return Result.Failure<GetGroupDto>("Title is required");
        }

        var groupEntity = new DomainLayer.Entities.Group
        {
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Title = groupInput.Title.Trim(),
            Position = await groupRepository.GetNextPositionAsync(),
            CreatedById = creatorId.Value
        };

        var addedGroup = await groupRepository.AddGroupAsync(groupEntity);
        if (addedGroup == null)
        {
            return Result.Failure<GetGroupDto>("Group couldn't be added");
        }

        return new GetGroupDto
        {
            Id = addedGroup.Id,
            CreatedAt = addedGroup.CreatedAt,
            UpdatedAt = addedGroup.UpdatedAt,
            Title = addedGroup.Title,
            Position = addedGroup.Position,
            CreatedBy = username
        };
    }
    public async Task<Result<GetUpdatedGroupDto>> UpdateGroupAsync(UpdateGroupDto updateGroup)
    {

        var group = await groupRepository.GetGroupByIdAsync(updateGroup.GroupId);
        if (group is null)
        {
            return Result.Failure<GetUpdatedGroupDto>($"No group with id {updateGroup.GroupId} found");
        }

        if (!string.IsNullOrWhiteSpace(updateGroup.Title))
        {
            group.Title = updateGroup.Title.Trim();
        }
        group.UpdatedAt = DateTime.UtcNow;

        var isSuccess = await groupRepository.SaveChangesAsync();
        if (!isSuccess)
        {
            return Result.Failure<GetUpdatedGroupDto>("Group couldn't be updated");
        }

        return new GetUpdatedGroupDto
        {
            Id = group.Id,
            CreatedAt = group.CreatedAt,
            UpdatedAt = group.UpdatedAt,
            Title = group.Title,
            Position = group.Position,
            CreatedBy = group.Creator.Username
        };
    }

    public async Task<Result<bool>> ReorderGroupAsync(Guid groupId, int newPosition)
    {
        var groups = (await groupRepository.GetGroupsAsync())
            .OrderBy(g => g.Position)
            .ToList();

        var group = groups.FirstOrDefault(g => g.Id == groupId);
        if (group is null)
        {
            return Result.Failure<bool>("Group not found");
        }

        groups.Remove(group);
        groups.Insert(Math.Clamp(newPosition, 0, groups.Count), group);

        for (var i = 0; i < groups.Count; i++)
        {
            groups[i].Position = i;
        }

        // Nothing to save is fine: the group was already at that position
        await groupRepository.SaveChangesAsync();
        return true;
    }

    public async Task<Result<bool>> DeleteGroupAsync(Guid groupId)
    {
        var isDeleted = await groupRepository.DeleteGroupAsync(groupId);
        if (!isDeleted)
        {
            return Result.Failure<bool>("Group couldn't be deleted");
        }
        return isDeleted;
    }
}
