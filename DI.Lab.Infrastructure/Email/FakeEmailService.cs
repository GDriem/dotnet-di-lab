namespace DI.Lab.Infrastructure.Email;

using DI.Lab.Domain.Interfaces;
using Microsoft.Extensions.Logging;

// Demonstrates: Keyed Service — registered with key "console", multiple implementations of same interface
public class FakeEmailService(ILogger<FakeEmailService> logger) : IEmailService
{
    public Task SendAsync(string to, string subject, string body)
    {
        logger.LogInformation("[CONSOLE] Sending email to {To} | Subject: {Subject}", to, subject);
        return Task.CompletedTask;
    }
}
