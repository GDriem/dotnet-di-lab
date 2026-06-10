namespace DI.Lab.Tests;

using DI.Lab.Domain.Entities;
using DI.Lab.Infrastructure.Repositories;

// Demonstrates: integration-style test against the real implementation — no mocks needed
public class InMemoryOrderRepositoryTests
{
    [Fact]
    public async Task SaveAndGet_ShouldReturnSameOrder()
    {
        var repo = new InMemoryOrderRepository();
        var order = new Order
        {
            Id            = Guid.NewGuid(),
            CustomerEmail = "test@example.com",
            CustomerId    = "customer-1",
            Total         = 150m,
            Status        = OrderStatus.Completed,
            CreatedAt     = DateTime.UtcNow
        };

        await repo.SaveAsync(order);
        var retrieved = await repo.GetByIdAsync(order.Id);

        Assert.NotNull(retrieved);
        Assert.Equal(order.Id,            retrieved.Id);
        Assert.Equal(order.CustomerEmail, retrieved.CustomerEmail);
        Assert.Equal(order.Total,         retrieved.Total);
        Assert.Equal(order.Status,        retrieved.Status);
    }

    [Fact]
    public async Task GetByIdAsync_WithUnknownId_ShouldReturnNull()
    {
        var repo   = new InMemoryOrderRepository();
        var result = await repo.GetByIdAsync(Guid.NewGuid());
        Assert.Null(result);
    }

    [Fact]
    public async Task SaveTwice_ShouldOverwriteWithLatestData()
    {
        var repo  = new InMemoryOrderRepository();
        var orderId = Guid.NewGuid();
        var order = new Order { Id = orderId, Status = OrderStatus.Processing, CustomerEmail = "a@b.com" };

        await repo.SaveAsync(order);
        order.Status = OrderStatus.Completed;
        await repo.SaveAsync(order);

        var retrieved = await repo.GetByIdAsync(orderId);
        Assert.Equal(OrderStatus.Completed, retrieved!.Status);
    }
}
