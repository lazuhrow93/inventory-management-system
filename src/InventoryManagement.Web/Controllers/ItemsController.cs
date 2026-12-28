using InventoryManagement.Web.Models;
using InventoryManagement.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Web.Controllers;

public class ItemsController(IInventoryApiClient api) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await api.GetItemsAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await api.GetItemAsync(id);
        return item is null ? NotFound() : View(item);
    }

    public IActionResult Create()
    {
        return View(new ItemViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ItemViewModel item)
    {
        if (!ModelState.IsValid)
            return View(item);

        var created = await api.CreateItemAsync(item);
        TempData["Message"] = $"Added \"{created.Name}\".";
        return RedirectToAction(nameof(Details), new { id = created.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await api.GetItemAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ItemViewModel item)
    {
        if (id != item.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(item);

        if (!await api.UpdateItemAsync(item))
            return NotFound();

        TempData["Message"] = $"Saved \"{item.Name}\".";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await api.GetItemAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await api.GetItemAsync(id);
        if (item is null || !await api.DeleteItemAsync(id))
            return NotFound();

        TempData["Message"] = $"Deleted \"{item.Name}\".";
        return RedirectToAction(nameof(Index));
    }
}
