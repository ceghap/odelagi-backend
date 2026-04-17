using Microsoft.EntityFrameworkCore;
using Odelagi.Backend.Data;
using Odelagi.Backend.Services;

namespace Odelagi.Backend.Services;

public interface IPlanEnforcer
{
    Task EnsureUserCapacityAsync();
}

public class PlanEnforcer : IPlanEnforcer
{
    private readonly AppDbContext _context;
    private readonly ITenantProvider _tenantProvider;

    public PlanEnforcer(AppDbContext context, ITenantProvider tenantProvider)
    {
        _context = context;
        _tenantProvider = tenantProvider;
    }

    public async Task EnsureUserCapacityAsync()
    {
        var tenantId = _tenantProvider.TenantId;
        if (tenantId == null) throw new InvalidOperationException("Tenant Context missing.");

        var tenant = await _context.Tenants.Include(t => t.Plan).FirstOrDefaultAsync(t => t.Id == tenantId);
        if (tenant == null || tenant.Plan == null) return; // If no explicit plan, assume infinite or default behavior

        int currentUsers = await _context.TenantUsers.CountAsync(tu => tu.TenantId == tenantId);

        if (currentUsers >= tenant.Plan.MaxUsers)
        {
            throw new UnauthorizedAccessException($"Plan Upgrade Required. Shop has reached the {tenant.Plan.MaxUsers} user maximum limit for the '{tenant.Plan.Name}' Plan.");
        }
    }
}
