using MicroShop.Orders.Api.Data;
using MicroShop.Orders.Api.Messaging;
using MicroShop.Orders.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Orders")
        ?? throw new InvalidOperationException("ConnectionStrings:Orders is missing.")));
builder.Services.AddSingleton<RabbitMqOrderPublisher>();
var app = builder.Build();

app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));
app.MapGet("/health/ready", async (OrdersDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct) ? Results.Ok(new { status = "ready" }) : Results.Problem("Database unavailable", statusCode: 503));

app.MapGet("/", async (OrdersDbContext db, CancellationToken ct) =>
    Results.Ok(await db.Orders.AsNoTracking().OrderByDescending(o => o.CreatedAtUtc).Take(100).ToListAsync(ct)));

app.MapGet("/{id:guid}", async (Guid id, OrdersDbContext db, CancellationToken ct) =>
{
    var order = await db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id, ct);
    return order is null ? Results.NotFound() : Results.Ok(order);
});

app.MapPost("/", async (CreateOrderRequest request, OrdersDbContext db, RabbitMqOrderPublisher publisher, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.CustomerId) || request.CustomerId.Length > 120 ||
        request.ProductId == Guid.Empty || request.Quantity is < 1 or > 1000)
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["request"] = ["CustomerId, ProductId and quantity (1–1000) are required."]
        });

    // Demo price only. Production flow must get authoritative price from Catalog.
    const decimal demoUnitPrice = 100m;
    var order = new Order
    {
        Id = Guid.NewGuid(), CustomerId = request.CustomerId.Trim(), ProductId = request.ProductId,
        Quantity = request.Quantity, UnitPrice = demoUnitPrice, Status = "Pending",
        CreatedAtUtc = DateTimeOffset.UtcNow
    };
    db.Orders.Add(order);
    await db.SaveChangesAsync(ct);

    try
    {
        await publisher.PublishAsync(new MicroShop.Contracts.OrderCreated(
            order.Id, order.CustomerId, order.ProductId, order.Quantity, order.UnitPrice, order.CreatedAtUtc), ct);
    }
    catch (Exception ex)
    {
        // Known dual-write gap; the order stays Pending until the Outbox milestone is implemented.
        app.Logger.LogError(ex, "Order {OrderId} saved but event publishing failed", order.Id);
        return Results.Problem(title: "Order saved but event publishing failed",
            detail: "The order remains Pending. Reconciliation is required.", statusCode: 503);
    }
    return Results.Created($"/{order.Id}", order);
});

app.Run();
public sealed record CreateOrderRequest(string CustomerId, Guid ProductId, int Quantity);
