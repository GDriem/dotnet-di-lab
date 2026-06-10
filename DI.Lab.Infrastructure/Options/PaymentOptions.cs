namespace DI.Lab.Infrastructure.Options;

using System.ComponentModel.DataAnnotations;

// Demonstrates: Options pattern — strongly-typed configuration, validated at startup via ValidateOnStart()
public class PaymentOptions
{
    [Required]
    public string ApiKey { get; set; } = string.Empty;

    [Range(1, 300)]
    public int TimeoutSeconds { get; set; }

    [Range(1, 10)]
    public int MaxRetries { get; set; }
}
