using InventoryManagement.Web.Models;

namespace InventoryManagement.Web.Services;

public interface IInventoryApiClient
{
    Task<IReadOnlyList<ItemViewModel>> GetItemsAsync();

    Task<ItemViewModel?> GetItemAsync(int id);

    Task<ItemViewModel> CreateItemAsync(ItemViewModel item);

    Task<bool> UpdateItemAsync(ItemViewModel item);

    Task<bool> DeleteItemAsync(int id);
}
