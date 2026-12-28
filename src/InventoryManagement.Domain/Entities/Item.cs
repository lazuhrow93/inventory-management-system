namespace InventoryManagement.Domain.Entities;

public class Item
{
    public int Id { get; set; }

    public int Quantity { get; set; }

    public string? Sku { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Category { get; set; }

    public string? Photo { get; set; }

    public bool IsArchived { get; set; }

    public int SupplierId { get; set; }

    public decimal Cost { get; set; }

    public decimal RetailPrice { get; set; }

    public string? Unit { get; set; }

    public string? Barcode { get; set; }
}
