namespace DI.Lab.Domain.Interfaces;

using DI.Lab.Domain.Entities;

// Demonstrates: repository interface — the contract that enables DI and testability via mocks
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id);
    Task SaveAsync(Order order);
    Task<IEnumerable<Order>> GetAllAsync();
}
