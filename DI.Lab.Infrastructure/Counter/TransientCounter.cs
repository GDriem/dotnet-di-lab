namespace DI.Lab.Infrastructure.Counter;

// Demonstrates: Transient lifetime — brand-new instance on every single resolution, even within the same request
public class TransientCounter : RequestCounterService { }
