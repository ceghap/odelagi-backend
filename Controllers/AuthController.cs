using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Odelagi.Backend.Data;
using Odelagi.Backend.Models;

namespace Odelagi.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.PhoneNumber == request.PhoneNumber);

        if (user == null)
        {
            // Auto register the user for MVP
            user = new User
            {
                PhoneNumber = request.PhoneNumber,
                Name = request.Name ?? "Anonymous user"
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        // Return a mock token based on User ID to let the PWA act as logged in
        return Ok(new { Token = $"mock-jwt-{user.Id}", UserId = user.Id, Name = user.Name });
    }
}

public class LoginRequest
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Name { get; set; }
}
