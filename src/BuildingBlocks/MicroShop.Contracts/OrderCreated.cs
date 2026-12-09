namespace MicroShop.Contracts;

public sealed record OrderCreated(
    Guid OrderId,
    string CustomerId,
    Guid ProductId,
    int Quantity,
    decimal UnitPrice,
    DateTimeOffset OccurredAtUtc);
