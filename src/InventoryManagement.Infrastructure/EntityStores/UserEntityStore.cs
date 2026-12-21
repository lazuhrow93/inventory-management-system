using InventoryManagement.Application.EntityStores;
using InventoryManagement.Domain;

namespace InventoryManagement.Infrastructure.EntityStores;

public class UserEntityStore(AppDbContext db) : EntityStore<User>(db), IUserEntityStore
{
}
