namespace DI.Lab.Infrastructure.Counter;

// Demonstrates: Scoped lifetime — one instance per HTTP request; same instance when resolved twice in the same scope
public class ScopedCounter : RequestCounterService { }
