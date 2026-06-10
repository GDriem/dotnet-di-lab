namespace DI.Lab.Domain.Interfaces;

// Demonstrates: interface that abstracts external service — swappable via DI without changing business logic
public interface IPaymentGateway
{
    Task<bool> ChargeAsync(string customerId, decimal amount);
}
