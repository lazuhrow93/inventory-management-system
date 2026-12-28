using InventoryManagement.Application;
using InventoryManagement.Application.EntityStores;
using InventoryManagement.Application.Queries;
using InventoryManagement.Domain;
using InventoryManagement.Infrastructure.Authentication;
using InventoryManagement.Infrastructure.EntityStores;
using InventoryManagement.Infrastructure.Queries;
using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInventoryServices(this IServiceCollection services)
    {
        services.AddScoped<IUserQueries, UserQueries>();
        services.AddScoped<IUserEntityStore, UserEntityStore>();
        services.AddScoped<IItemEntityStore, ItemEntityStore>();
        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        return services;
    }
}
