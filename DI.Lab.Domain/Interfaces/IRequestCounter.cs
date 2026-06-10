namespace DI.Lab.Domain.Interfaces;

// Demonstrates: interface shared by three lifetime registrations (Singleton/Scoped/Transient)
public interface IRequestCounter
{
    Guid InstanceId { get; }
    int Count { get; }
    int Increment();
}
