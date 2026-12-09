using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Features.CardItem.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JustDoItAPI.Controllers;

[ApiController]
[Route("api/carditem")]
[Authorize]
public class CardItemController(ICardItemService cardItemService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCardItems()
    {
        var cardItems = await cardItemService.GetCardItemsAsync();
        if (cardItems.IsFailure)
        {
            return BadRequest(new {error = cardItems.Error});
        }

        return Ok(cardItems.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCardItemById(Guid id)
    {
        var cardItem = await cardItemService.GetCardItemByIdAsync(id);
        if (cardItem.IsFailure)
        {
            return NotFound(new { error = cardItem.Error });
        }

        return Ok(cardItem.Value);
    }

    [HttpPost]
    public async Task<IActionResult> AddCardItem([FromBody] AddCardItemDto addCardItemDto)
    {
        var isAdded = await cardItemService.AddCardItemAsync(addCardItemDto);
        if (isAdded.IsFailure)
        {
            return BadRequest(new {error =  isAdded.Error});
        }

        return Ok(isAdded.Value);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCardItem([FromBody] UpdateCardItemDto updateCardItemDto)
    {
        var isUpdated = await cardItemService.UpdateCardItemAsync(updateCardItemDto);
        if (isUpdated.IsFailure)
        {
            return BadRequest(new { error = isUpdated.Error });
        }

        return Ok(isUpdated.Value);
    }

    /// <summary>
    /// Drag and drop: moves the card to a group (column) at a 0-based position.
    /// </summary>
    [HttpPatch("{id:guid}/move")]
    public async Task<IActionResult> MoveCardItem(Guid id, [FromBody] MoveCardItemDto moveCardItemDto)
    {
        var isMoved = await cardItemService.MoveCardItemAsync(id, moveCardItemDto);
        if (isMoved.IsFailure)
        {
            return BadRequest(new { error = isMoved.Error });
        }

        return Ok(isMoved.Value);
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> ToggleCompleted(Guid id)
    {
        var isCompleted = await cardItemService.ToggleCompletedAsync(id);
        if (isCompleted.IsFailure)
        {
            return BadRequest(new { error = isCompleted.Error });
        }

        return Ok(isCompleted.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCardItem(Guid id)
    {
        var isDeleted = await cardItemService.RemoveCardItemAsync(id);
        if (isDeleted.IsFailure)
        {
            return BadRequest(new { error = isDeleted.Error });
        }

        return Ok(isDeleted.Value);
    }

}
