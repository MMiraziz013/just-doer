using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.CardItem.DTOs;
using DomainLayer.Enums;

namespace ApplicationLayer.Features.CardItem;

public class CardItemService(
    ICardItemRepository cardItemRepository,
    ICurrentUserService currentUserService,
    IGroupRepository groupRepository,
    IAutoMapper autoMapper) : ICardItemService
{
    public async Task<Result<GetCardItemDto>> GetCardItemByIdAsync(Guid cardItemId)
    {
        var card = await cardItemRepository.GetCardItemByIdAsync(cardItemId);
        if (card == null)
        {
            return Result.Failure<GetCardItemDto>("Card not found");
        }

        var cardItemDto = autoMapper.ToGetCardItemDto(card);

        if (cardItemDto is null)
        {
            return Result.Failure<GetCardItemDto>("Card can't be handled");
        }

        return cardItemDto;
    }

    public async Task<Result<List<GetCardItemDto>>> GetCardItemsAsync()
    {
        var cardItems = await cardItemRepository.GetCardItems();
        var cardItemsDtos = cardItems
            .Select(ci=> autoMapper.ToGetCardItemDto(ci)).ToList();

        return cardItemsDtos!;
    }

    public async Task<Result<GetCardItemDto>> AddCardItemAsync(AddCardItemDto addCardItemDto)
    {
        var creatorId = currentUserService.UserId;
        var username = currentUserService.Username;

        if (creatorId is null || username is null) return Result.Failure<GetCardItemDto>("Not logged in");

        var group = await groupRepository.GetGroupByIdAsync(addCardItemDto.GroupId);
        if (group is null)
            return Result.Failure<GetCardItemDto>("Group not found");

        addCardItemDto.Title = addCardItemDto.Title.ToLowerInvariant();

        var toAdd = new DomainLayer.Entities.CardItem()
        {
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Title = addCardItemDto.Title,
            Description = addCardItemDto.Description,
            GroupId = addCardItemDto.GroupId,
            Group = group,
            IsCompleted = addCardItemDto.IsCompleted,
            Deadline = addCardItemDto.Deadline,
            CreatorId = creatorId.Value,
        };

        var exists = await cardItemRepository.Exists(toAdd.Title);
        if (exists)
        {
            return Result.Failure<GetCardItemDto>("Card item already exists");
        }

        var isAdded = await cardItemRepository.AddCardItem(toAdd);
        if (isAdded is null)
        {
            return Result.Failure<GetCardItemDto>("Card item could not be added");
        }

        var createdCardItemDto = autoMapper.ToGetCardItemDto(isAdded);
        if (createdCardItemDto is null)
        {
            return Result.Failure<GetCardItemDto>("Card item could not be created");
        }

        createdCardItemDto.Creator = username;

        return createdCardItemDto;

    }

    public async Task<Result<GetCardItemDto>> UpdateCardItemAsync(UpdateCardItemDto updateCardItemDto)
    {
        var cardItem = await cardItemRepository.GetCardItemByIdAsync(updateCardItemDto.Id);
        if (cardItem == null)
        {
            return Result.Failure<GetCardItemDto>("Card item not found");
        }

        if (!string.IsNullOrEmpty(updateCardItemDto.Title))
        {
            cardItem.Title = updateCardItemDto.Title!;
        }

        if (!string.IsNullOrEmpty(updateCardItemDto.Description))
        {
            cardItem.Description = updateCardItemDto.Description!;
        }

        if (updateCardItemDto.Deadline is not null)
        {
            cardItem.Deadline = updateCardItemDto.Deadline.Value;
        }

        var isUpdated = await cardItemRepository.UpdateCardItem(cardItem);

        if (isUpdated == false)
        {
            return Result.Failure<GetCardItemDto>("Card item could not be updated");
        }

        var updatedCardItemDto = autoMapper.ToGetCardItemDto(cardItem);
        if (updatedCardItemDto is null)
        {
            return  Result.Failure<GetCardItemDto>("Card item could not be returned");
        }

        return updatedCardItemDto;
    }

    public async Task<Result<bool>> ChangeGroupAsync(Guid groupId, Guid cardItemId)
    {
        var group = await groupRepository.GetGroupByIdAsync(groupId);
        if (group is null)
        {
            return  Result.Failure<bool>("Group not found");
        }

        var cardItem = await cardItemRepository.GetCardItemByIdAsync(cardItemId);
        if (cardItem is null)
        {
            return Result.Failure<bool>("Card item not found");
        }

        cardItem.GroupId = groupId;
        var isUpdated = await cardItemRepository.UpdateCardItem(cardItem);
        if (!isUpdated)
        {
            return Result.Failure<bool>("Card item could not be updated");
        }

        return  true;
    }

    public async Task<Result<bool>> RemoveCardItemAsync(Guid cardItemId)
    {
        var cardItem = await cardItemRepository.GetCardItemByIdAsync(cardItemId);
        if (cardItem == null)
        {
            return Result.Failure<bool>("No such card item");
        }

        var isRemoved = await cardItemRepository.RemoveCardItem(cardItem.Id);
        return isRemoved;
    }

    public async Task<Result<bool>> ChangeStatusAsync(Guid cardItemId, CardStatus cardStatus)
    {
        var cardItem = await cardItemRepository.GetCardItemByIdAsync(cardItemId);
        if (cardItem is null)
        {
            return Result.Failure<bool>("No such card item");
        }

        cardItem.IsCompleted = cardItem.IsCompleted ? cardItem.IsCompleted = false : cardItem.IsCompleted = true;
        var isUpdated = await cardItemRepository.UpdateCardItem(cardItem);
        // if (!isUpdated)
        // {
        //     return Result.Failure<bool>("Unable to change the status");
        // }

        return isUpdated;
    }
}