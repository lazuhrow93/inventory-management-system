using InventoryManagement.Application.EntityStores;

namespace InventoryManagement.Infrastructure.EntityStores;

public abstract class EntityStore<TEntity>(AppDbContext db) : IEntityStore<TEntity>
    where TEntity : class
{
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        db.Set<TEntity>().Add(entity);
        await db.SaveChangesAsync(cancellationToken);
    }
}
