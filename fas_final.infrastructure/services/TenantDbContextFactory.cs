using fas_final.infrastructure.data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;

namespace fas_final.infrastructure.services;

public class TenantDbContextFactory : ITenantDbContextFactory
{
    private readonly ITenantDatabaseResolver _resolver;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantDbContextFactory(
        ITenantDatabaseResolver resolver,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor)
    {
        _resolver = resolver;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }

    private bool IsLocalRequested()
    {
        var headers = _httpContextAccessor.HttpContext?.Request?.Headers;
        if (headers != null && headers.TryGetValue("X-Database-Mode", out var modeVal))
        {
            return string.Equals(modeVal.ToString(), "Local", StringComparison.OrdinalIgnoreCase);
        }
        var query = _httpContextAccessor.HttpContext?.Request?.Query;
        if (query != null && query.TryGetValue("dbMode", out var qVal))
        {
            return string.Equals(qVal.ToString(), "Local", StringComparison.OrdinalIgnoreCase);
        }
        return false;
    }

    public async Task<TenantCrmDbContext> CreateAsync(int companyId)
    {
        bool isLocal = IsLocalRequested();
        var databaseInfo = await _resolver.GetDatabaseInfoAsync(companyId, isLocal);

        string connectionString;
        if (isLocal || databaseInfo.ServerName.Contains("(localdb)", StringComparison.OrdinalIgnoreCase))
        {
            connectionString = $@"Server=(localdb)\MSSQLLocalDB;Database={databaseInfo.DatabaseName};Integrated Security=True;MultipleActiveResultSets=True;Connect Timeout=60;TrustServerCertificate=True;";
        }
        else
        {
            var userId = _configuration[$"TenantCredentials:{databaseInfo.CredentialKey}:UserId"];
            var password = _configuration[$"TenantCredentials:{databaseInfo.CredentialKey}:Password"];

            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException($"Credentials not found for key '{databaseInfo.CredentialKey}'.");
            }

            connectionString =
                $"Server={databaseInfo.ServerName};" +
                $"Database={databaseInfo.DatabaseName};" +
                $"User Id={userId};" +
                $"Password={password};" +
                $"Encrypt=True;" +
                $"TrustServerCertificate=True;" +
                $"MultipleActiveResultSets=True;";
        }

        var options = new DbContextOptionsBuilder<TenantCrmDbContext>()
            .UseSqlServer(connectionString, sqlServer =>
            {
                sqlServer.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                sqlServer.CommandTimeout(120);
            })
            .Options;

        return new TenantCrmDbContext(options);
    }

    public Task<TenantCrmDbContext> CreateForTenantAsync(string tenantName)
    {
        return CreateForTenantAsync(tenantName, IsLocalRequested());
    }

    public Task<TenantCrmDbContext> CreateForTenantAsync(string tenantName, bool isLocalMode)
    {
        var principal = _httpContextAccessor.HttpContext?.User;
        var claimTenant = principal?.FindFirst("TenantName")?.Value;
        if (principal?.Identity?.IsAuthenticated != true || string.IsNullOrWhiteSpace(claimTenant))
            throw new InvalidOperationException("An authenticated tenant claim is required.");
        if (!string.Equals(tenantName, claimTenant, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The requested tenant does not match the authenticated tenant.");

        string connectionString;
        if (isLocalMode)
        {
            connectionString = $@"Server=(localdb)\MSSQLLocalDB;Database={claimTenant.Trim()};Integrated Security=True;MultipleActiveResultSets=True;Connect Timeout=60;TrustServerCertificate=True;";
        }
        else
        {
            connectionString = _configuration.GetConnectionString(claimTenant.Trim())
                ?? throw new InvalidOperationException($"No connection string is configured for tenant '{tenantName}'.");
        }

        var options = new DbContextOptionsBuilder<TenantCrmDbContext>()
            .UseSqlServer(connectionString, sqlServer =>
            {
                sqlServer.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                sqlServer.CommandTimeout(120);
            })
            .Options;

        return Task.FromResult(new TenantCrmDbContext(options));
    }
}
