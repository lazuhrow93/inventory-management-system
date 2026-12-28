using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Web.Models;

public class ItemViewModel
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string? Name { get; set; }

    [Required, StringLength(64), Display(Name = "SKU")]
    public string? Sku { get; set; }

    [StringLength(2000)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string? Category { get; set; }

    [StringLength(500), Url, Display(Name = "Photo URL")]
    public string? Photo { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Required, StringLength(20)]
    public string? Unit { get; set; } = "each";

    [Range(0, 999_999_999), DataType(DataType.Currency)]
    public decimal Cost { get; set; }

    [Range(0, 999_999_999), DataType(DataType.Currency), Display(Name = "Retail price")]
    public decimal RetailPrice { get; set; }

    [StringLength(50)]
    public string? Barcode { get; set; }

    [Range(0, int.MaxValue), Display(Name = "Supplier ID")]
    public int SupplierId { get; set; }

    [Display(Name = "Retired")]
    public bool IsArchived { get; set; }

    public static readonly string[] Units = ["each", "box", "pound", "foot"];
}
