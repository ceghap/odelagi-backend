namespace Odelagi.Backend.Services;

public interface IWhatsAppClient
{
    Task SendMessageAsync(string phoneNumber, string message);
}

public class MockWhatsAppService : IWhatsAppClient
{
    private readonly ILogger<MockWhatsAppService> _logger;

    public MockWhatsAppService(ILogger<MockWhatsAppService> logger)
    {
        _logger = logger;
    }

    public Task SendMessageAsync(string phoneNumber, string message)
    {
        // In a real MVP, this hits a Twilio/Meta API endpoint.
        _logger.LogInformation("📲 [WHATSAPP HTTP MOCK] Sent to {PhoneNumber}: {Message}", phoneNumber, message);
        return Task.CompletedTask;
    }
}
