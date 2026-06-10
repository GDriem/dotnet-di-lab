namespace DI.Lab.Infrastructure.Options;

using System.ComponentModel.DataAnnotations;

// Demonstrates: Options pattern with Data Annotations validation — fails fast at startup if config is missing
public class EmailOptions
{
    [Required]
    public string SmtpHost { get; set; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; set; }

    public bool UseSsl { get; set; }

    [Required]
    [EmailAddress]
    public string FromAddress { get; set; } = string.Empty;
}
