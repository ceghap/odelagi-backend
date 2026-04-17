namespace Odelagi.Backend.Models;

public class TenantUser
{
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    
    public Guid UserId { get; set; }
    public User? User { get; set; }
    
    public int CurrentStamps { get; set; } = 0;
    public int TotalRewardsEarned { get; set; } = 0;
}
