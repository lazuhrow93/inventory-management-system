using System.ComponentModel.DataAnnotations;
using InventoryManagement.Application.EntityStores;
using InventoryManagement.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Api.Controllers;

public record CreateItemRequest(
    [Required, StringLength(64)] string Sku,
    [Required, StringLength(200)] string Name,
    [StringLength(2000)] string? Description,
    [StringLength(100)] string? Category,
    [StringLength(500)] string? Photo,
    int Quantity,
    int SupplierId,
    [Range(0, double.MaxValue)] decimal Cost,
    [Range(0, double.MaxValue)] decimal RetailPrice,
    [StringLength(20)] string? Unit,
    [StringLength(50)] string? Barcode);

[ApiController]
[Route("api/items")]
public class ItemsController(IItemEntityStore itemStore) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = "ManageItems")]
    public async Task<ActionResult<Item>> Create(CreateItemRequest request, CancellationToken cancellationToken)
    {
        var item = new Item
        {
            Sku = request.Sku,
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            Photo = request.Photo,
            Quantity = request.Quantity,
            SupplierId = request.SupplierId,
            Cost = request.Cost,
            RetailPrice = request.RetailPrice,
            Unit = request.Unit,
            Barcode = request.Barcode
        };

        await itemStore.AddAsync(item, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, item);
    }
}
