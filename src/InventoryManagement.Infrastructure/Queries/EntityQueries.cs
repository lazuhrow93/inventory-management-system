using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Queries;

public abstract class EntityQueries<TEntity>(AppDbContext db) where TEntity : class
{
    protected IQueryable<TEntity> Query => db.Set<TEntity>().AsNoTracking();
}
