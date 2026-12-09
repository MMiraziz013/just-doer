using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Features.Group.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JustDoItAPI.Controllers;

[ApiController]
[Route("api/group")]
public class GroupController(IGroupService groupService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetGroupById(Guid id)
    {
        var group = await groupService.GetGroupByIdAsync(id);
        if (group.IsFailure)
        {
            return BadRequest(new {error  = group.Error});
        }

        return Ok(group.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetGroups()
    {
        var groups = await groupService.GetGroupsAsync();
        if (groups.IsFailure)
        {
            return NotFound(new {error  = groups.Error});
        }
        return Ok(groups.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddGroup([FromBody] AddGroupDto groupDto)
    {
        var addedGroup = await groupService.AddGroupAsync(groupDto);
        if (addedGroup.IsFailure)
        {
            return BadRequest(new { error = addedGroup.Error });
        }

        return Ok(addedGroup.Value);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateGroup([FromBody] UpdateGroupDto groupDto)
    {
        var updatedGroup = await groupService.UpdateGroupAsync(groupDto);
        if (updatedGroup.IsFailure)
        {
            return BadRequest(new {error = updatedGroup.Error});
        }

        return Ok(updatedGroup.Value);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteGroup(Guid id)
    {
        var isDeleted = await groupService.DeleteGroupAsync(id);
        if (isDeleted.IsFailure)
        {
            return NotFound(new {error =  isDeleted.Error});
        }

        return Ok(isDeleted.Value);
    }
}