using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.CardItem.DTOs;
using ApplicationLayer.Features.Group.DTOs;

namespace ApplicationLayer.Features.Group;

public class GroupService(IGroupRepository groupRepository,
    IUserRepository userRepository,
    ICurrentUserService currentUserService) : IGroupService
{
    public async Task<Result<GetGroupDto>> GetGroupByIdAsync(Guid groupId)
    {
        var group = await groupRepository.GetGroupByIdAsync(groupId);
        if (group == null)
        {
            return Result.Failure<GetGroupDto>("Group not found");
        }

        var groupDto = new GetGroupDto
        {
            Id = group.Id,
            CreatedAt = group.CreatedAt,
            UpdatedAt = group.UpdatedAt,
            Title = group.Title,
            CardItemsMinimal = new List<GetCardItemMinimalDto>(group.CardItems.Select(ci => new GetCardItemMinimalDto
            {
                Id = ci.Id,
                CreatedAt = ci.CreatedAt,
                UpdatedAt = ci.UpdatedAt,
                Title = ci.Title,
                Description = ci.Description,
                IsCompleted = ci.IsCompleted,
                Deadline = ci.Deadline,
                CreatedBy = ci.Creator.Username,
            })),
            CreatedBy = group.Creator.Username,
        };

        return groupDto;
    }

    public async Task<Result<ICollection<GetGroupDto>>> GetGroupsAsync()
    {
        var groups = await groupRepository.GetGroupsAsync();
        var groupDtos = groups.Select(group => new GetGroupDto
            {
                Id = group.Id,
                CreatedAt = group.CreatedAt,
                UpdatedAt = group.UpdatedAt,
                Title = group.Title,
                CardItemsMinimal = new List<GetCardItemMinimalDto>(group.CardItems.Select(ci => new GetCardItemMinimalDto
                {
                    Id = ci.Id,
                    CreatedAt = ci.CreatedAt,
                    UpdatedAt = ci.UpdatedAt,
                    Title = ci.Title,
                    Description = ci.Description,
                    IsCompleted = ci.IsCompleted,
                    Deadline = ci.Deadline,
                    CreatedBy = ci.Creator.Username,
                })),
                CreatedBy = group.Creator.Username,
            })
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

        groupInput.Title = groupInput.Title.ToLower();

        var groupEntity = new DomainLayer.Entities.Group
        {
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Title = groupInput.Title,
            CreatedById = creatorId.Value
        };

        var exists = await groupRepository.Exists(groupEntity.Title);

        if (exists)
        {
            return Result.Failure<GetGroupDto>("Group already exists");
        }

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
            group.Title = updateGroup.Title;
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
            CreatedBy = group.Creator.Username
        };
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