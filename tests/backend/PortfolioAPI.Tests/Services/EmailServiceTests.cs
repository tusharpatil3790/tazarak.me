using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using PortfolioAPI.Services;
using Xunit;

namespace PortfolioAPI.Tests.Services;

// These tests only cover configuration validation, which fails before any SMTP connection is attempted.
public class EmailServiceTests
{
    private static readonly Dictionary<string, string?> FullSettings = new()
    {
        ["EmailSettings:SmtpHost"] = "smtp.example.invalid",
        ["EmailSettings:SmtpPort"] = "587",
        ["EmailSettings:SmtpUsername"] = "test@example.com",
        ["EmailSettings:SmtpPassword"] = "password",
        ["EmailSettings:FromEmail"] = "noreply@example.com",
        ["EmailSettings:FromName"] = "Portfolio",
        ["EmailSettings:AdminEmail"] = "admin@example.com",
    };

    private static EmailService CreateService(params string[] keysToRemove)
    {
        var settings = new Dictionary<string, string?>(FullSettings);
        foreach (var key in keysToRemove)
        {
            settings.Remove($"EmailSettings:{key}");
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        return new EmailService(configuration, Mock.Of<ILogger<EmailService>>());
    }

    [Theory]
    [InlineData("SmtpHost")]
    [InlineData("SmtpUsername")]
    [InlineData("SmtpPassword")]
    [InlineData("FromEmail")]
    public async Task SendEmailAsync_Throws_WhenRequiredSettingMissing(string missingKey)
    {
        var service = CreateService(missingKey);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.SendEmailAsync("recipient@example.com", "Subject", "<p>Body</p>"));

        Assert.Contains(missingKey, ex.Message);
    }

    [Fact]
    public async Task SendContactFormEmailAsync_Throws_WhenAdminEmailMissing()
    {
        var service = CreateService("AdminEmail");

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.SendContactFormEmailAsync("John Doe", "john@example.com", "Hello", "Message", "+1234567890"));

        Assert.Contains("AdminEmail", ex.Message);
    }
}
