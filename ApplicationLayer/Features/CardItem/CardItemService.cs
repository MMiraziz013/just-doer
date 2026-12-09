using ApplicationLayer.Common.Extensions;
using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.CardItem.DTOs;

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

        if (string.IsNullOrWhiteSpace(addCardItemDto.Title))
            return Result.Failure<GetCardItemDto>("Title is required");

        var group = await groupRepository.GetGroupByIdAsync(addCardItemDto.GroupId);
        if (group is null)
            return Result.Failure<GetCardItemDto>("Group not found");

        var toAdd = new DomainLayer.Entities.CardItem()
        {
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Title = addCardItemDto.Title.Trim(),
            Description = addCardItemDto.Description,
            GroupId = addCardItemDto.GroupId,
            Group = group,
            IsCompleted = addCardItemDto.IsCompleted,
            Deadline = addCardItemDto.Deadline.ToUtc(),
            Position = await cardItemRepository.GetNextPositionAsync(addCardItemDto.GroupId),
            CreatorId = creatorId.Value,
        };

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

        if (!string.IsNullOrWhiteSpace(updateCardItemDto.Title))
        {
            cardItem.Title = updateCardItemDto.Title.Trim();
        }

        if (updateCardItemDto.Description is not null)
        {
            cardItem.Description = updateCardItemDto.Description;
        }

        if (updateCardItemDto.ClearDeadline)
        {
            cardItem.Deadline = null;
        }
        else if (updateCardItemDto.Deadline is not null)
        {
            cardItem.Deadline = updateCardItemDto.Deadline.ToUtc();
        }

        if (updateCardItemDto.IsCompleted is not null)
        {
            cardItem.IsCompleted = updateCardItemDto.IsCompleted.Value;
        }

        // Saving nothing (no field changed) is not an error
        await cardItemRepository.UpdateCardItem(cardItem);

        var updatedCardItemDto = autoMapper.ToGetCardItemDto(cardItem);
        if (updatedCardItemDto is null)
        {
            return  Result.Failure<GetCardItemDto>("Card item could not be returned");
        }

        return updatedCardItemDto;
    }

    public async Task<Result<bool>> MoveCardItemAsync(Guid cardItemId, MoveCardItemDto moveCardItemDto)
    {
        var cardItem = await cardItemRepository.GetCardItemByIdAsync(cardItemId);
        if (cardItem is null)
        {
            return Result.Failure<bool>("Card item not found");
        }

        var targetGroup = await groupRepository.GetGroupByIdAsync(moveCardItemDto.GroupId);
        if (targetGroup is null)
        {
            return  Result.Failure<bool>("Group not found");
        }

        // Take the card out of its current column and close the gap
        var sourceCards = await cardItemRepository.GetCardItemsByGroupIdAsync(cardItem.GroupId);
        sourceCards.RemoveAll(c => c.Id == cardItem.Id);
        Reindex(sourceCards);

        // Put it into the target column at the requested position
        var targetCards = cardItem.GroupId == targetGroup.Id
            ? sourceCards
            : await cardItemRepository.GetCardItemsByGroupIdAsync(targetGroup.Id);

        targetCards.Insert(Math.Clamp(moveCardItemDto.Position, 0, targetCards.Count), cardItem);
        cardItem.GroupId = targetGroup.Id;
        cardItem.Group = targetGroup;
        Reindex(targetCards);

        // Dropping a card where it already was changes nothing, which is still a success
        await cardItemRepository.SaveChangesAsync();
        return true;
    }

    public async Task<Result<bool>> RemoveCardItemAsync(Guid cardItemId)
    {
        var cardItem = await cardItemRepository.GetCardItemByIdAsync(cardItemId);
        if (cardItem == null)
        {
            return Result.Failure<bool>("No such card item");
        }

        var groupId = cardItem.GroupId;
        var isRemoved = await cardItemRepository.RemoveCardItem(cardItem.Id);
        if (!isRemoved)
        {
            return Result.Failure<bool>("Card item could not be removed");
        }

        var remaining = await cardItemRepository.GetCardItemsByGroupIdAsync(groupId);
        Reindex(remaining);
        await cardItemRepository.SaveChangesAsync();

        return true;
    }

    public async Task<Result<bool>> ToggleCompletedAsync(Guid cardItemId)
    {
        var cardItem = await cardItemRepository.GetCardItemByIdAsync(cardItemId);
        if (cardItem is null)
        {
            return Result.Failure<bool>("No such card item");
        }

        cardItem.IsCompleted = !cardItem.IsCompleted;
        var isUpdated = await cardItemRepository.UpdateCardItem(cardItem);
        if (!isUpdated)
        {
            return Result.Failure<bool>("Unable to change the status");
        }

        return cardItem.IsCompleted;
    }

    private static void Reindex(List<DomainLayer.Entities.CardItem> cards)
    {
        for (var i = 0; i < cards.Count; i++)
        {
            cards[i].Position = i;
        }
    }
}
