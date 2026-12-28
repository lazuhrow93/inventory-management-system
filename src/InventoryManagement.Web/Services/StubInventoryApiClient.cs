using InventoryManagement.Web.Models;

namespace InventoryManagement.Web.Services;

public class StubInventoryApiClient : IInventoryApiClient
{
    private readonly Lock _lock = new();
    private readonly List<ItemViewModel> _items =
    [
        new() { Id = 1, Name = "Classic Tee", Sku = "TEE-CLS-001", Description = "Cotton crew-neck t-shirt.", Category = "Apparel", Quantity = 40, Unit = "each", Cost = 4.50m, RetailPrice = 15.00m, Barcode = "012345678905", SupplierId = 1 },
        new() { Id = 2, Name = "Shipping Box, Medium", Sku = "BOX-MED-010", Description = "12 x 12 x 8 in corrugated box.", Category = "Packaging", Quantity = 250, Unit = "box", Cost = 0.85m, RetailPrice = 2.00m, SupplierId = 2 },
        new() { Id = 3, Name = "Copper Wire 14 AWG", Sku = "WIR-CU-14", Description = "Solid copper wire sold by the foot.", Category = "Electrical", Quantity = 1200, Unit = "foot", Cost = 0.22m, RetailPrice = 0.60m, Barcode = "036000291452", SupplierId = 3 },
        new() { Id = 4, Name = "Coffee Beans, House Blend", Sku = "COF-HSE-1LB", Category = "Grocery", Quantity = 3, Unit = "pound", Cost = 6.10m, RetailPrice = 14.99m, SupplierId = 4 },
        new() { Id = 5, Name = "Canvas Tote", Sku = "TOT-CNV-002", Category = "Apparel", Quantity = 0, Unit = "each", Cost = 3.00m, RetailPrice = 12.00m, SupplierId = 1, IsArchived = true }
    ];
    private int _nextId = 6;

    public Task<IReadOnlyList<ItemViewModel>> GetItemsAsync()
    {
        lock (_lock)
        {
            IReadOnlyList<ItemViewModel> items = _items.OrderBy(i => i.Name).Select(Copy).ToList();
            return Task.FromResult(items);
        }
    }

    public Task<ItemViewModel?> GetItemAsync(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            return Task.FromResult(item is null ? null : Copy(item));
        }
    }

    public Task<ItemViewModel> CreateItemAsync(ItemViewModel item)
    {
        lock (_lock)
        {
            var created = Copy(item);
            created.Id = _nextId++;
            _items.Add(created);
            return Task.FromResult(Copy(created));
        }
    }

    public Task<bool> UpdateItemAsync(ItemViewModel item)
    {
        lock (_lock)
        {
            var index = _items.FindIndex(i => i.Id == item.Id);
            if (index < 0)
                return Task.FromResult(false);

            _items[index] = Copy(item);
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteItemAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_items.RemoveAll(i => i.Id == id) > 0);
        }
    }

    private static ItemViewModel Copy(ItemViewModel source) => new()
    {
        Id = source.Id,
        Name = source.Name,
        Sku = source.Sku,
        Description = source.Description,
        Category = source.Category,
        Photo = source.Photo,
        Quantity = source.Quantity,
        Unit = source.Unit,
        Cost = source.Cost,
        RetailPrice = source.RetailPrice,
        Barcode = source.Barcode,
        SupplierId = source.SupplierId,
        IsArchived = source.IsArchived
    };
}
