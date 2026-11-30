using fas_final.infrastructure.data;

namespace fas_final.infrastructure.services;

public interface ITenantDbContextFactory
{
    Task<TenantCrmDbContext> CreateAsync(int companyId);
    Task<TenantCrmDbContext> CreateForTenantAsync(string tenantName);
    Task<TenantCrmDbContext> CreateForTenantAsync(string tenantName, bool isLocalMode);
}
