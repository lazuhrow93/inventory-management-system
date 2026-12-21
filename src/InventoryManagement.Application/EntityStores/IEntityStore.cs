namespace InventoryManagement.Application.EntityStores;

public interface IEntityStore<TEntity> where TEntity : class
{
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
}
