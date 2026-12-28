using InventoryManagement.Application.EntityStores;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.EntityStores;

public class ItemEntityStore(AppDbContext db) : EntityStore<Item>(db), IItemEntityStore
{
}
