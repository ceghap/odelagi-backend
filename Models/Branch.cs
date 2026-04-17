namespace Odelagi.Backend.Models;

public class Branch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    
    public string Name { get; set; } = string.Empty;
    public string QrCodeKey { get; set; } = string.Empty;
}
