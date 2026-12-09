using ApplicationLayer.Common.Interfaces;
using DataLayer.Persistence.Configurations;
using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Persistence;

public class DataContext : DbContext, IDataContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<CardItem> CardItems => Set<CardItem>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Label> Labels => Set<Label>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //TODO: Apply all configurations from THIS assembly (Infrastructure)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserConfigurations).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RefreshTokenConfigurations).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskItemConfigurations).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GroupConfigurations).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CardItemConfigurations).Assembly);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LabelConfigurations).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Auto-set CreatedAt and UpdatedAt
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.Id = entry.Entity.Id == Guid.Empty ? Guid.NewGuid() : entry.Entity.Id;
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        await Database.MigrateAsync(cancellationToken);
    }

    public void SyncCollection<T>(ICollection<T> existing, ICollection<T> updated)
        where T : class
    {
        var toRemove = existing
            .Where(e => !updated.Any(u => GetId(e).Equals(GetId(u))))
            .ToList();

        foreach (var item in toRemove)
            existing.Remove(item);

        foreach (var u in updated)
        {
            var match = existing.FirstOrDefault(e => GetId(e).Equals(GetId(u)));
            if (match is null)
                existing.Add(u);
            else
                Entry(match).CurrentValues.SetValues(u);
        }
    }


    private static object GetId<T>(T entity) where T : class
    {
        var prop = entity.GetType().GetProperty("Id")
                   ?? throw new InvalidOperationException($"{typeof(T).Name} has no Id property");
        return prop.GetValue(entity)!;
    }
}
