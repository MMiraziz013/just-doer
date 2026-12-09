using ApplicationLayer.Common.Interfaces;
using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Persistence.Repositories;

public class LabelRepository(IDataContext dataContext) : ILabelRepository
{
    public async Task<List<Label>> GetLabelsAsync()
    {
        return await dataContext.Labels
            .OrderBy(l => l.Title)
            .ToListAsync();
    }

    public async Task<Label?> GetLabelByIdAsync(Guid labelId)
    {
        return await dataContext.Labels.FirstOrDefaultAsync(l => l.Id == labelId);
    }

    public async Task<List<Label>> GetLabelsByIdsAsync(IEnumerable<Guid> labelIds)
    {
        var ids = labelIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        return await dataContext.Labels
            .Where(l => ids.Contains(l.Id))
            .ToListAsync();
    }

    public async Task<Label?> AddLabelAsync(Label label)
    {
        await dataContext.Labels.AddAsync(label);
        var isAdded = await dataContext.SaveChangesAsync() > 0;
        return isAdded ? label : null;
    }

    public async Task<bool> RemoveLabelAsync(Label label)
    {
        dataContext.Labels.Remove(label);
        return await dataContext.SaveChangesAsync() > 0;
    }

    public async Task<bool> Exists(string title)
    {
        return await dataContext.Labels.AnyAsync(l => l.Title.ToLower() == title.ToLower());
    }
}
