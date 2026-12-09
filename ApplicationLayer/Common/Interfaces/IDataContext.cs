using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApplicationLayer.Common.Interfaces;

public interface IDataContext
{
    DbSet<User> Users { get; }
    DbSet<TaskItem> TaskItems { get; }
    DbSet<CardItem> CardItems { get; }
    DbSet<Group> Groups { get; }
    DbSet<Label> Labels { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task MigrateAsync(CancellationToken cancellationToken = default);
}
