using ApplicationLayer.Features.TaskItem.DTOs;

namespace ApplicationLayer.Common.Interfaces;

public interface ITaskItemService
{

    Task<GetTaskItemDto> GetTaskItemByIdAsync(Guid id);

    Task<GetTaskItemMinimalDto> GetTaskItemMinimalByIdAsync(Guid id);

    Task<List<GetTaskItemDto>> GetTaskItemsIdAsync();

    Task<List<GetTaskItemMinimalDto>> GetTaskItemsMinimalAsync();

    Task<GetTaskItemDto> AddTaskItemAsync(AddTaskItemDto dto);

    //TODO: Finish the rest of the methods

}