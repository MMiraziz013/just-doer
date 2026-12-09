using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Features.Label.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JustDoItAPI.Controllers;

[ApiController]
[Route("api/label")]
[Authorize]
public class LabelController(ILabelService labelService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetLabels()
    {
        var labels = await labelService.GetLabelsAsync();
        if (labels.IsFailure)
        {
            return BadRequest(new { error = labels.Error });
        }

        return Ok(labels.Value);
    }

    [HttpPost]
    public async Task<IActionResult> AddLabel([FromBody] AddLabelDto addLabelDto)
    {
        var added = await labelService.AddLabelAsync(addLabelDto);
        if (added.IsFailure)
        {
            return BadRequest(new { error = added.Error });
        }

        return Ok(added.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteLabel(Guid id)
    {
        var isDeleted = await labelService.RemoveLabelAsync(id);
        if (isDeleted.IsFailure)
        {
            return NotFound(new { error = isDeleted.Error });
        }

        return Ok(isDeleted.Value);
    }
}
