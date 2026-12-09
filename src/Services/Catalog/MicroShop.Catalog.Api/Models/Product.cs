namespace MicroShop.Catalog.Api.Models;
public sealed class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
