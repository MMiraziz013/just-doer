using ApplicationLayer.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JustDoItAPI.Controllers;

[ApiController]
[Route("api/user")]
[Authorize]
public class UserController(IUserService userService) : ControllerBase
{
    /// <summary>
    /// All active users, e.g. for the assignee picker.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await userService.GetUsersAsync();
        if (users.IsFailure)
        {
            return BadRequest(new { error = users.Error });
        }

        return Ok(users.Value);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var user = await userService.GetCurrentUserAsync();
        if (user.IsFailure)
        {
            return Unauthorized(new { error = user.Error });
        }

        return Ok(user.Value);
    }
}
