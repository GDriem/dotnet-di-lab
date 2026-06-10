namespace DI.Lab.Domain.Interfaces;

// Demonstrates: interface with multiple implementations — foundation for Keyed Services
public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
}
