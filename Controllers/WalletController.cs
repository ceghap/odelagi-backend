using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Odelagi.Backend.Data;

namespace Odelagi.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WalletController : ControllerBase
{
    private readonly AppDbContext _context;

    public WalletController(AppDbContext context)
    {
        _context = context;
    }

    // Notice we do NOT inject ITenantProvider here.
    // If the request hits localhost:5000/api/wallet without a subdomain header, 
    // TenantResolverMiddleware leaves TenantId = null. 
    // AppDbContext GlobalQueryFilters gracefully ignore nulls, grabbing EVERYTHING!
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetGlobalWallet(Guid userId)
    {
        var activeMemberships = await _context.TenantUsers
            .Include(tu => tu.Tenant)
            .Where(tu => tu.UserId == userId)
            .Select(tu => new
            {
                ShopName = tu.Tenant!.Name,
                Subdomain = tu.Tenant.SubdomainPrefix,
                Balance = tu.CurrentStamps,
                LifetimeRewards = tu.TotalRewardsEarned
            })
            .ToListAsync();

        return Ok(activeMemberships);
    }
}
