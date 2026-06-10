namespace DI.Lab.Infrastructure.Payment;

using DI.Lab.Domain.Interfaces;
using Microsoft.Extensions.Logging;

// Demonstrates: Scoped service wrapping an external API — fake implementation with simulated latency
public class FakePaymentGateway(ILogger<FakePaymentGateway> logger) : IPaymentGateway
{
    public async Task<bool> ChargeAsync(string customerId, decimal amount)
    {
        logger.LogInformation("[PAYMENT] Charging ${Amount:F2} to customer {CustomerId}", amount, customerId);
        await Task.Delay(100); // simulated network round-trip
        logger.LogInformation("[PAYMENT] Charge successful for customer {CustomerId}", customerId);
        return true;
    }
}
