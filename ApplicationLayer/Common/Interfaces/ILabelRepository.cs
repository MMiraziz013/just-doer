using DomainLayer.Entities;

namespace ApplicationLayer.Common.Interfaces;

public interface ILabelRepository
{
    Task<List<Label>> GetLabelsAsync();
    Task<Label?> GetLabelByIdAsync(Guid labelId);
    Task<List<Label>> GetLabelsByIdsAsync(IEnumerable<Guid> labelIds);
    Task<Label?> AddLabelAsync(Label label);
    Task<bool> RemoveLabelAsync(Label label);
    Task<bool> Exists(string title);
}
