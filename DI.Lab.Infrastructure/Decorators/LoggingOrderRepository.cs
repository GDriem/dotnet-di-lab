namespace DI.Lab.Infrastructure.Decorators;

using DI.Lab.Domain.Entities;
using DI.Lab.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

// Demonstrates: Decorator pattern — wraps IOrderRepository transparently, adding logging as a cross-cutting concern
public class LoggingOrderRepository(
    IOrderRepository inner,
    ILogger<LoggingOrderRepository> logger) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(Guid id)
    {
        logger.LogInformation("[DECORATOR] GetByIdAsync({Id}) →", id);
        var sw = Stopwatch.StartNew();
        var result = await inner.GetByIdAsync(id);
        sw.Stop();
        logger.LogInformation("[DECORATOR] GetByIdAsync({Id}) ← {Result} [{Elapsed}ms]",
            id, result is null ? "null" : "Order", sw.ElapsedMilliseconds);
        return result;
    }

    public async Task SaveAsync(Order order)
    {
        logger.LogInformation("[DECORATOR] SaveAsync({Id}, Status={Status}) →", order.Id, order.Status);
        var sw = Stopwatch.StartNew();
        await inner.SaveAsync(order);
        sw.Stop();
        logger.LogInformation("[DECORATOR] SaveAsync({Id}) ← done [{Elapsed}ms]",
            order.Id, sw.ElapsedMilliseconds);
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        logger.LogInformation("[DECORATOR] GetAllAsync() →");
        var sw = Stopwatch.StartNew();
        var result = await inner.GetAllAsync();
        var list = result.ToList();
        sw.Stop();
        logger.LogInformation("[DECORATOR] GetAllAsync() ← {Count} orders [{Elapsed}ms]",
            list.Count, sw.ElapsedMilliseconds);
        return list;
    }
}
