namespace DI.Lab.Infrastructure.Repositories;

using DI.Lab.Domain.Entities;
using DI.Lab.Domain.Interfaces;
using System.Collections.Concurrent;

// Demonstrates: concrete repository implementation — registered as Scoped, one instance per HTTP request
public class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _store = new();

    public Task<Order?> GetByIdAsync(Guid id) =>
        Task.FromResult(_store.GetValueOrDefault(id));

    public Task SaveAsync(Order order)
    {
        _store[order.Id] = order;
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Order>> GetAllAsync() =>
        Task.FromResult<IEnumerable<Order>>(_store.Values.ToList());
}
