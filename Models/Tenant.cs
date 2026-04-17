namespace Odelagi.Backend.Models;

public class Tenant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string SubdomainPrefix { get; set; } = string.Empty;
    
    public Guid? PlanId { get; set; }
    public Plan? Plan { get; set; }
}
