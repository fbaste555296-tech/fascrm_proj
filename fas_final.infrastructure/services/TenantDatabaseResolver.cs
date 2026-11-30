using fas_final.infrastructure.data;
using Microsoft.EntityFrameworkCore;

namespace fas_final.infrastructure.services;

public class TenantDatabaseResolver : ITenantDatabaseResolver
{
    private readonly MasterCrmDbContext _masterDb;

    public TenantDatabaseResolver(MasterCrmDbContext masterDb)
    {
        _masterDb = masterDb;
    }

    public async Task<TenantDatabaseInfo> GetDatabaseInfoAsync(int companyId, bool isLocalMode = false)
    {
        var tenantDatabase = await _masterDb.CompanyDatabases
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.CompanyId == companyId &&
                x.IsActive);

        if (tenantDatabase == null)
        {
            throw new InvalidOperationException(
                $"No active tenant database found for CompanyId {companyId}.");
        }

        string server = isLocalMode ? @"(localdb)\MSSQLLocalDB" : tenantDatabase.ServerName;
        string dbName = isLocalMode ? (tenantDatabase.CredentialKey ?? tenantDatabase.DatabaseName) : tenantDatabase.DatabaseName;

        return new TenantDatabaseInfo
        {
            ServerName = server,
            DatabaseName = dbName,
            CredentialKey = tenantDatabase.CredentialKey ?? string.Empty,
            SubscriptionTier = tenantDatabase.SubscriptionTier ?? "Basic",
            IsLocalMode = isLocalMode,
            ConnectionString = isLocalMode
                ? $@"Server=(localdb)\MSSQLLocalDB;Database={dbName};Integrated Security=True;MultipleActiveResultSets=True;Connect Timeout=60;TrustServerCertificate=True;"
                : string.Empty
        };
    }

    public async Task<TenantDatabaseInfo> GetDatabaseInfoForTenantAsync(string tenantName, bool isLocalMode = false)
    {
        var tenantDatabase = await _masterDb.CompanyDatabases
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                (x.CredentialKey == tenantName || x.DatabaseName == tenantName) &&
                x.IsActive);

        string server = isLocalMode ? @"(localdb)\MSSQLLocalDB" : (tenantDatabase?.ServerName ?? string.Empty);
        string dbName = isLocalMode ? tenantName : (tenantDatabase?.DatabaseName ?? tenantName);
        string tier = tenantDatabase?.SubscriptionTier ?? "Basic";

        return new TenantDatabaseInfo
        {
            ServerName = server,
            DatabaseName = dbName,
            CredentialKey = tenantName,
            SubscriptionTier = tier,
            IsLocalMode = isLocalMode,
            ConnectionString = isLocalMode
                ? $@"Server=(localdb)\MSSQLLocalDB;Database={dbName};Integrated Security=True;MultipleActiveResultSets=True;Connect Timeout=60;TrustServerCertificate=True;"
                : string.Empty
        };
    }
}
