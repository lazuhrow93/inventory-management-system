using InventoryManagement.Domain;

namespace InventoryManagement.Application;

public interface ITokenService
{
    string CreateToken(User user);
}
