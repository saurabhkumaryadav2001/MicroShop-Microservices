using MicroShop.Orders.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace MicroShop.Orders.Api.Data;
public sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.CustomerId).HasMaxLength(120).IsRequired();
            entity.Property(o => o.UnitPrice).HasPrecision(18, 2);
            entity.Property(o => o.Status).HasMaxLength(30).IsRequired();
            entity.HasIndex(o => new { o.CustomerId, o.CreatedAtUtc });
        });
    }
}
