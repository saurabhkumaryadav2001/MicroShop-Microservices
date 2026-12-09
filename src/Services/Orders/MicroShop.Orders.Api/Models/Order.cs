namespace MicroShop.Orders.Api.Models;
public sealed class Order
{
    public Guid Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTimeOffset CreatedAtUtc { get; set; }
}
