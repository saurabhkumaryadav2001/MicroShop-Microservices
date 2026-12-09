using MicroShop.Catalog.Api.Data;
using MicroShop.Catalog.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Catalog")
        ?? throw new InvalidOperationException("ConnectionStrings:Catalog is missing.")));
var app = builder.Build();

app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));
app.MapGet("/health/ready", async (CatalogDbContext db, CancellationToken ct) =>
    await db.Database.CanConnectAsync(ct) ? Results.Ok(new { status = "ready" }) : Results.Problem("Database unavailable", statusCode: 503));

app.MapGet("/products", async (CatalogDbContext db, CancellationToken ct) =>
    Results.Ok(await db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct)));

app.MapGet("/products/{id:guid}", async (Guid id, CatalogDbContext db, CancellationToken ct) =>
{
    var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapPost("/products", async (CreateProductRequest request, CatalogDbContext db, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 160 || request.Price < 0 || request.Stock < 0)
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["request"] = ["Name (max 160 chars) is required; price and stock must be non-negative."]
        });

    var product = new Product
    {
        Id = Guid.NewGuid(), Name = request.Name.Trim(), Description = request.Description?.Trim(),
        Price = request.Price, Stock = request.Stock, CreatedAtUtc = DateTimeOffset.UtcNow
    };
    db.Products.Add(product);
    await db.SaveChangesAsync(ct);
    return Results.Created($"/products/{product.Id}", product);
});

app.Run();
public sealed record CreateProductRequest(string Name, string? Description, decimal Price, int Stock);
