using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.TaskItem.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JustDoItAPI.Controllers;

[ApiController]
[Route("api/taskitem")]
[Authorize]
public class TaskItemController(ITaskItemService taskItemService) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTaskItemById(Guid id)
    {
        var taskItem = await taskItemService.GetTaskItemByIdAsync(id);
        if (taskItem.IsFailure)
        {
            return NotFound(new { error = taskItem.Error });
        }

        return Ok(taskItem.Value);
    }

    [HttpPost]
    public async Task<IActionResult> AddTaskItem([FromBody] AddTaskItemDto addTaskItemDto)
    {
        var added = await taskItemService.AddTaskItemAsync(addTaskItemDto);
        if (added.IsFailure)
        {
            return BadRequest(new { error = added.Error });
        }

        return Ok(added.Value);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTaskItem(Guid id, [FromBody] UpdateTaskItemDto updateTaskItemDto)
    {
        updateTaskItemDto.Id = id;
        var updated = await taskItemService.UpdateTaskItemAsync(updateTaskItemDto);
        if (updated.IsFailure)
        {
            return BadRequest(new { error = updated.Error });
        }

        return Ok(updated.Value);
    }

    [HttpPatch("{id:guid}/complete")]
    public async Task<IActionResult> ToggleCompleted(Guid id)
    {
        var toggled = await taskItemService.ToggleCompletedAsync(id);
        if (toggled.IsFailure)
        {
            return BadRequest(new { error = toggled.Error });
        }

        return Ok(toggled.Value);
    }

    [HttpPut("{id:guid}/assignees")]
    public async Task<IActionResult> SetAssignees(Guid id, [FromBody] SetIdsDto setIdsDto)
    {
        var updated = await taskItemService.SetAssigneesAsync(id, setIdsDto.Ids);
        if (updated.IsFailure)
        {
            return BadRequest(new { error = updated.Error });
        }

        return Ok(updated.Value);
    }

    [HttpPut("{id:guid}/labels")]
    public async Task<IActionResult> SetLabels(Guid id, [FromBody] SetIdsDto setIdsDto)
    {
        var updated = await taskItemService.SetLabelsAsync(id, setIdsDto.Ids);
        if (updated.IsFailure)
        {
            return BadRequest(new { error = updated.Error });
        }

        return Ok(updated.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTaskItem(Guid id)
    {
        var isDeleted = await taskItemService.RemoveTaskItemAsync(id);
        if (isDeleted.IsFailure)
        {
            return BadRequest(new { error = isDeleted.Error });
        }

        return Ok(isDeleted.Value);
    }
}
