namespace Odelagi.Backend.Models;

public class TenantSetting
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    
    public int RewardThreshold { get; set; } = 10;
    public string RewardDescription { get; set; } = "Get 1 Free Coffee!";
}
