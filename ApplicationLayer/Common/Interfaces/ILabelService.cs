using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.Label.DTOs;

namespace ApplicationLayer.Common.Interfaces;

public interface ILabelService
{
    Task<Result<List<GetLabelDto>>> GetLabelsAsync();
    Task<Result<GetLabelDto>> AddLabelAsync(AddLabelDto addLabelDto);
    Task<Result<bool>> RemoveLabelAsync(Guid labelId);
}
