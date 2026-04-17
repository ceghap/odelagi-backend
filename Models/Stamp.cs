namespace Odelagi.Backend.Models;

public enum StampStatus
{
    Pending,
    Approved,
    Rejected
}

public class Stamp
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid UserId { get; set; }
    public User? User { get; set; }
    
    public Guid BranchId { get; set; }
    public Branch? Branch { get; set; }
    
    public StampStatus Status { get; set; } = StampStatus.Pending;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
