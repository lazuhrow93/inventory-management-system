using InventoryManagement.Domain;

namespace InventoryManagement.Application.Queries;

public interface IUserQueries
{
    Task<User?> GetUserByUsernameAsync(string username);
}
