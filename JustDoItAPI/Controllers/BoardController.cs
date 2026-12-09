using ApplicationLayer.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JustDoItAPI.Controllers;

[ApiController]
[Route("api/board")]
[Authorize]
public class BoardController(IGroupService groupService) : ControllerBase
{
    /// <summary>
    /// The whole board in one call: columns (groups) in order, each with its cards in order.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetBoard()
    {
        var board = await groupService.GetGroupsAsync();
        if (board.IsFailure)
        {
            return BadRequest(new { error = board.Error });
        }

        return Ok(board.Value);
    }
}
