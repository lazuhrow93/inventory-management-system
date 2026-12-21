using InventoryManagement.Application.EntityStores;
using InventoryManagement.Application.Queries;
using InventoryManagement.Domain;
using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.Application;

public interface IAuthenticationService
{
    Task<User?> CreateAsync(string username, string password);
    Task<User?> Authorize(string username, string password);
}

public class AuthenticationService(IPasswordHasher<User> passwordHasher,
    IUserQueries users,
    IUserEntityStore userStore) : IAuthenticationService
{
    public async Task<User?> Authorize(string username, string password)
    {
        var user = await users.GetUserByUsernameAsync(username);
        if (user == null)
            return null;

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        return result == PasswordVerificationResult.Failed ? null : user;
    }

    public async Task<User?> CreateAsync(string username, string password)
    {
        var existingUser = await users.GetUserByUsernameAsync(username);
        if (existingUser != null)
            return null;
        var newUser = new User
        {
            Username = username,
            PasswordHash = passwordHasher.HashPassword(null!, password)
        };

        await userStore.AddAsync(newUser);

        return newUser;
    }
}
