using System.Text.Json;

namespace Odelagi.Backend.Models;

public class Plan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int MaxUsers { get; set; } = 100;
    public int MaxMonthlyBroadcasts { get; set; } = 0;
    
    // Configurable JSON dictionary for dynamic features
    public string FeaturesJson { get; set; } = "{}";
}
