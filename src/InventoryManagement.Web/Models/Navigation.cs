namespace InventoryManagement.Web.Models;

public record NavLink(string Title, string? Slug = null, string? Requirement = null);

public record NavSection(string Heading, IReadOnlyList<NavLink> Links);

public static class Navigation
{
    public static readonly IReadOnlyList<NavSection> Sections =
    [
        new("Overview",
        [
            new("Dashboard", "dashboard", "7.5 Summary screen and 6.1 low-stock alerts")
        ]),
        new("Catalog",
        [
            new("Inventory items"),
            new("Import from spreadsheet", "import", "1.5 Add or update many products at once")
        ]),
        new("Stock",
        [
            new("Stock on hand", "stock-on-hand", "2.1 On hand, promised, free to sell and on order per location"),
            new("Stock history", "stock-history", "2.2 Every change to a product's stock"),
            new("Adjustments", "adjustments", "2.3 Correct stock for damage, theft or items found"),
            new("Transfers", "transfers", "2.4 Move stock between locations"),
            new("Stock counts", "stock-counts", "5.1 Full stock counts with review and approval")
        ]),
        new("Purchasing",
        [
            new("Suppliers", "suppliers", "3.1 Supplier list with contacts, lead times and prices"),
            new("Purchase orders", "purchase-orders", "3.2 Create, send and track purchase orders"),
            new("Receiving", "receiving", "3.3 Record deliveries against purchase orders")
        ]),
        new("Sales",
        [
            new("Customers", "customers", "4.1 Customer details"),
            new("Sales orders", "sales-orders", "4.1 and 4.2 Orders, reservations and shipping")
        ]),
        new("Insights",
        [
            new("Reports", "reports", "7.1 to 7.4 Stock, valuation and history reports")
        ]),
        new("Admin",
        [
            new("Users and roles", "users", "8.1 and 8.2 Accounts, roles and location access"),
            new("Settings", "settings", "8.3 Company details, reasons and units of measure")
        ])
    ];

    public static NavLink? Find(string slug) =>
        Sections.SelectMany(s => s.Links).FirstOrDefault(l => l.Slug == slug);
}
