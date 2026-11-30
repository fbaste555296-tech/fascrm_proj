namespace fas_final.infrastructure.services;

public interface ITenantDatabaseResolver
{
    Task<TenantDatabaseInfo> GetDatabaseInfoAsync(int companyId, bool isLocalMode = false);
    Task<TenantDatabaseInfo> GetDatabaseInfoForTenantAsync(string tenantName, bool isLocalMode = false);
}
