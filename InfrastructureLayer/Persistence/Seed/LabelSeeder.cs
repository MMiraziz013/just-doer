using ApplicationLayer.Common.Interfaces;
using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Task = System.Threading.Tasks.Task;

namespace DataLayer.Persistence.Seed;

public class LabelSeeder
{
    private static readonly (string Title, string Color)[] DefaultLabels =
    [
        ("Bug", "#ef4444"),
        ("Feature", "#3b82f6"),
        ("Urgent", "#f97316"),
        ("Design", "#a855f7"),
    ];

    private readonly IDataContext _context;
    private readonly ILogger<LabelSeeder> _logger;

    public LabelSeeder(IDataContext context, ILogger<LabelSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        if (await _context.Labels.AnyAsync())
        {
            _logger.LogInformation("Labels already exist, skipping seed.");
            return;
        }

        foreach (var (title, color) in DefaultLabels)
        {
            _context.Labels.Add(new Label { Title = title, Color = color });
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Default labels created.");
    }
}
