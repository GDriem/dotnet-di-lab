namespace DI.Lab.Tests;

using DI.Lab.Domain.Entities;
using DI.Lab.Domain.Interfaces;
using DI.Lab.Domain.Services;
using Moq;

// Demonstrates: unit tests using mocks — the main reward of Constructor Injection
public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repoMock    = new();
    private readonly Mock<IEmailService>    _emailMock   = new();
    private readonly Mock<IPaymentGateway>  _paymentMock = new();
    private readonly OrderService           _sut;

    public OrderServiceTests()
    {
        _sut = new OrderService(_repoMock.Object, _emailMock.Object, _paymentMock.Object);
    }

    [Fact]
    public async Task ProcessOrder_ShouldSaveAndNotify()
    {
        _paymentMock
            .Setup(p => p.ChargeAsync(It.IsAny<string>(), It.IsAny<decimal>()))
            .ReturnsAsync(true);

        var order = await _sut.ProcessOrderAsync("customer@example.com", 100m);

        // SaveAsync se llama: al crear, al fallar/completar — al menos 2 veces
        _repoMock.Verify(r => r.SaveAsync(It.IsAny<Order>()), Times.AtLeast(2));
        _emailMock.Verify(e => e.SendAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    [Fact]
    public async Task WhenPaymentFails_ShouldNotSendEmail()
    {
        _paymentMock
            .Setup(p => p.ChargeAsync(It.IsAny<string>(), It.IsAny<decimal>()))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _sut.ProcessOrderAsync("customer@example.com", 100m));

        // Si el pago falla, el email NUNCA debe enviarse
        _emailMock.Verify(e => e.SendAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task WithInvalidEmail_ShouldThrowArgumentException()
    {
        // Validación de email antes de cualquier llamada a infraestructura
        await Assert.ThrowsAsync<ArgumentException>(
            () => _sut.ProcessOrderAsync("no-es-un-email", 50m));

        _repoMock.Verify(r => r.SaveAsync(It.IsAny<Order>()), Times.Never);
        _paymentMock.Verify(p => p.ChargeAsync(It.IsAny<string>(), It.IsAny<decimal>()), Times.Never);
    }
}
