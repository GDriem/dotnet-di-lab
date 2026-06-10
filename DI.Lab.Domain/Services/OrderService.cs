namespace DI.Lab.Domain.Services;

using DI.Lab.Domain.Entities;
using DI.Lab.Domain.Interfaces;
using System.Text.RegularExpressions;

// Demonstrates: Constructor Injection — all dependencies declared in the primary constructor, resolved by the container
public class OrderService(
    IOrderRepository repository,
    IEmailService emailService,
    IPaymentGateway paymentGateway)
{
    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public async Task<Order> ProcessOrderAsync(string customerEmail, decimal total)
    {
        if (!EmailRegex.IsMatch(customerEmail))
            throw new ArgumentException($"Invalid email format: {customerEmail}", nameof(customerEmail));

        var order = new Order
        {
            Id            = Guid.NewGuid(),
            CustomerId    = Guid.NewGuid().ToString(),
            CustomerEmail = customerEmail,
            Total         = total,
            Status        = OrderStatus.Processing,
            CreatedAt     = DateTime.UtcNow
        };

        await repository.SaveAsync(order);

        var charged = await paymentGateway.ChargeAsync(order.CustomerId, order.Total);
        if (!charged)
        {
            order.Status = OrderStatus.Failed;
            await repository.SaveAsync(order);
            throw new InvalidOperationException($"Payment failed for order {order.Id}");
        }

        await emailService.SendAsync(
            order.CustomerEmail,
            "Order Confirmation",
            $"Your order {order.Id} for ${order.Total:F2} has been confirmed.");

        order.Status = OrderStatus.Completed;
        await repository.SaveAsync(order);
        return order;
    }
}
