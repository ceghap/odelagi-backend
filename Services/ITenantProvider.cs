namespace Odelagi.Backend.Services;

public interface ITenantProvider
{
    Guid? TenantId { get; }
    void SetTenantId(Guid tenantId);
}

public class TenantProvider : ITenantProvider
{
    public Guid? TenantId { get; private set; }

    public void SetTenantId(Guid tenantId)
    {
        TenantId = tenantId;
    }
}
