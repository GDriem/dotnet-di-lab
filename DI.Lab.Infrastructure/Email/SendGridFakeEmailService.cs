namespace DI.Lab.Infrastructure.Email;

using DI.Lab.Domain.Interfaces;
using Microsoft.Extensions.Logging;

// Demonstrates: Keyed Service — alternate implementation registered with key "sendgrid"
public class SendGridFakeEmailService(ILogger<SendGridFakeEmailService> logger) : IEmailService
{
    public Task SendAsync(string to, string subject, string body)
    {
        logger.LogInformation(
            "[SENDGRID] Dispatching via SendGrid API to {To} | Subject: {Subject}", to, subject);
        return Task.CompletedTask;
    }
}
