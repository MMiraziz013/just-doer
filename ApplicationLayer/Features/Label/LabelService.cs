using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.Label.DTOs;

namespace ApplicationLayer.Features.Label;

public class LabelService(
    ILabelRepository labelRepository,
    IAutoMapper autoMapper) : ILabelService
{
    public async Task<Result<List<GetLabelDto>>> GetLabelsAsync()
    {
        var labels = await labelRepository.GetLabelsAsync();
        var labelDtos = labels
            .Select(l => autoMapper.ToGetLabelDto(l)!)
            .ToList();

        return labelDtos;
    }

    public async Task<Result<GetLabelDto>> AddLabelAsync(AddLabelDto addLabelDto)
    {
        if (string.IsNullOrWhiteSpace(addLabelDto.Title))
        {
            return Result.Failure<GetLabelDto>("Title is required");
        }

        var title = addLabelDto.Title.Trim();
        if (await labelRepository.Exists(title))
        {
            return Result.Failure<GetLabelDto>("Label already exists");
        }

        var label = new DomainLayer.Entities.Label
        {
            Title = title,
            Color = addLabelDto.Color
        };

        var added = await labelRepository.AddLabelAsync(label);
        if (added is null)
        {
            return Result.Failure<GetLabelDto>("Label could not be added");
        }

        return autoMapper.ToGetLabelDto(added)!;
    }

    public async Task<Result<bool>> RemoveLabelAsync(Guid labelId)
    {
        var label = await labelRepository.GetLabelByIdAsync(labelId);
        if (label is null)
        {
            return Result.Failure<bool>("Label not found");
        }

        var isRemoved = await labelRepository.RemoveLabelAsync(label);
        if (!isRemoved)
        {
            return Result.Failure<bool>("Label could not be removed");
        }

        return true;
    }
}
