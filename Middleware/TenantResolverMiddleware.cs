using Microsoft.EntityFrameworkCore;
using Odelagi.Backend.Data;
using Odelagi.Backend.Services;

namespace Odelagi.Backend.Middleware;

public class TenantResolverMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolverMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantProvider tenantProvider, AppDbContext dbContext)
    {
        // For development, allow passing a "x-tenant-id" header or "x-subdomain" header to make local mocking easier.
        var subdomain = context.Request.Headers["x-subdomain"].FirstOrDefault();
        
        if (string.IsNullOrEmpty(subdomain))
        {
            // Fallback to Host parsing
            var hostParts = context.Request.Host.Host.Split('.');
            if (hostParts.Length > 1 && hostParts[0] != "www" && hostParts[0] != "localhost")
            {
                subdomain = hostParts[0];
            }
        }

        if (!string.IsNullOrEmpty(subdomain))
        {
            // Warning: Usually it's better to cache this mapping so we don't query DB on every single request.
            var tenant = await dbContext.Tenants.FirstOrDefaultAsync(t => t.SubdomainPrefix == subdomain);
            if (tenant != null)
            {
                tenantProvider.SetTenantId(tenant.Id);
            }
        }

        await _next(context);
    }
}
