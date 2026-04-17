using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using Odelagi.Backend.Data;
using Odelagi.Backend.Models;
using Odelagi.Backend.Hubs;
using Odelagi.Backend.Services;

namespace Odelagi.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StampsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IHubContext<StaffHub> _hubContext;
    private readonly ITenantProvider _tenantProvider;
    private readonly IPlanEnforcer _planEnforcer;

    public StampsController(AppDbContext context, IHubContext<StaffHub> hubContext, ITenantProvider tenantProvider, IPlanEnforcer planEnforcer)
    {
        _context = context;
        _hubContext = hubContext;
        _tenantProvider = tenantProvider;
        _planEnforcer = planEnforcer;
    }

    [HttpPost("request")]
    public async Task<IActionResult> RequestStamp([FromBody] StampScanRequest request)
    {
        var branch = await _context.Branches.FirstOrDefaultAsync(b => b.QrCodeKey == request.QrCodeKey);
        if (branch == null) return NotFound("Branch or Shop not found from this QR.");

        var user = await _context.Users.FindAsync(request.UserId);
        if (user == null) return Unauthorized("Invalid user");

        var checkExistingPending = await _context.Stamps
            .AnyAsync(s => s.UserId == request.UserId && s.BranchId == branch.Id && s.Status == StampStatus.Pending);
            
        if (checkExistingPending)
        {
            return BadRequest("You already have a pending stamp request for this shop.");
        }

        // 🛑 Enforce Hard Business Tier Limits!
        try 
        {
            await _planEnforcer.EnsureUserCapacityAsync();
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(402, new { Message = ex.Message }); // 402 Payment Required
        }

        var stamp = new Stamp
        {
            UserId = user.Id,
            BranchId = branch.Id,
            Status = StampStatus.Pending
        };

        _context.Stamps.Add(stamp);
        await _context.SaveChangesAsync();

        // 🚀 Push real-time SignalR event to Staff connected for this specific Shop!
        var tenantIdStr = _tenantProvider.TenantId?.ToString();
        if (!string.IsNullOrEmpty(tenantIdStr))
        {
            await _hubContext.Clients.Group(tenantIdStr).SendAsync("StampRequested", new { 
                StampId = stamp.Id, 
                CustomerName = user.Name,
                CustomerPhone = user.PhoneNumber,
                RequestedAt = stamp.CreatedAt
            });
        }
        
        return Ok(new { Message = "Stamp requested successfully. Please wait for staff approval.", StampId = stamp.Id });
    }

    [HttpGet("pending/{branchId}")]
    public async Task<IActionResult> GetPendingStamps(Guid branchId)
    {
        var pendingStamps = await _context.Stamps
            .Include(s => s.User)
            .Where(s => s.BranchId == branchId && s.Status == StampStatus.Pending)
            .OrderBy(s => s.CreatedAt)
            .Select(s => new {
                StampId = s.Id,
                CustomerName = s.User!.Name,
                CustomerPhone = s.User!.PhoneNumber,
                RequestedAt = s.CreatedAt
            })
            .ToListAsync();

        return Ok(pendingStamps);
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> ApproveStamp(Guid id)
    {
        var stamp = await _context.Stamps.FindAsync(id);
        if (stamp == null) return NotFound();

        stamp.Status = StampStatus.Approved;
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Stamp approved" });
    }
}

public class StampScanRequest
{
    public Guid UserId { get; set; }
    public string QrCodeKey { get; set; } = string.Empty;
}
