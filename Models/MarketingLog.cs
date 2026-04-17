namespace Odelagi.Backend.Models;

public class MarketingLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    
    public string MessageContent { get; set; } = string.Empty;
    public int RecipientCount { get; set; } = 0;
    
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}
