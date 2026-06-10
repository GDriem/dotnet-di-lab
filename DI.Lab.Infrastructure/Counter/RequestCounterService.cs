namespace DI.Lab.Infrastructure.Counter;

using DI.Lab.Domain.Interfaces;

// Demonstrates: base counter class registered three times with different lifetimes to reveal their behavior
public class RequestCounterService : IRequestCounter
{
    private int _count;

    public Guid InstanceId { get; } = Guid.NewGuid();
    public int Count => _count;
    public int Increment() => Interlocked.Increment(ref _count);
}
