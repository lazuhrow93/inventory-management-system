using InventoryManagement.Application.Queries;
using InventoryManagement.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Queries;

public class UserQueries(AppDbContext db) : EntityQueries<User>(db), IUserQueries
{
    public Task<User?> GetUserByUsernameAsync(string username) =>
        Query.SingleOrDefaultAsync(u => u.Username == username);
}
