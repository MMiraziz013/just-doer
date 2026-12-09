using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Features.CardItem.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace JustDoItAPI.Controllers;

[ApiController]
[Route("api/carditem")]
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
            return BadRequest(new { error = cardItem.Error });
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
    [Authorize]
    public async Task<IActionResult> UpdateCardItem([FromBody] UpdateCardItemDto updateCardItemDto)
    {
        var isUpdated = await cardItemService.UpdateCardItemAsync(updateCardItemDto);
        if (isUpdated.IsFailure)
        {
            return BadRequest(isUpdated.Error);
        }

        return Ok(isUpdated.Value);
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteCardItem(Guid id)
    {
        var isDeleted = await cardItemService.RemoveCardItemAsync(id);
        if (isDeleted.IsFailure)
        {
            return BadRequest(isDeleted.Error);
        }

        return Ok(isDeleted.Value);
    }

}